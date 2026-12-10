"""usage: rebase_patch.py old.patch vanilla_media_old/ vanilla_simatch_old/ vanilla_media_new/ vanilla_simatch_new/ new.patch
(unpacked archives). Made for SI's 27.2.0 update, 10 Dec 2026.
Rebase media.patch onto SI's 27.2.0 files, in canonical lines throughout (no write/re-parse round trips):
files SI didn't change keep their old patch sections verbatim; the files SI changed get our changes merged with SI's
(SI's change taken wherever our lines are untouched; ours kept where we changed the same line) and new hunks."""
import sys, os, re, subprocess, tempfile, filecmp
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from canon import *
from applyref import read_patches, apply_file, mask_line, A_RX
oldp, m1, s1, m2, s2, outp = sys.argv[1:7]
C = 3
def L(p): return lines(parse(open(p, 'rb').read().decode('utf-8')))
def ops(a, b):
    with tempfile.NamedTemporaryFile('w', delete=False, encoding='utf-8') as fa, tempfile.NamedTemporaryFile('w', delete=False, encoding='utf-8') as fb:
        fa.write('\n'.join(a) + '\n'); fb.write('\n'.join(b) + '\n')
    d = subprocess.run(['diff', fa.name, fb.name], capture_output=True, text=True, encoding='utf-8').stdout
    os.unlink(fa.name); os.unlink(fb.name); r = []
    for l in d.split('\n'):
        m = re.match(r'^(\d+)(?:,(\d+))?([acd])(\d+)(?:,(\d+))?$', l)
        if not m: continue
        a1, a2, op, b1, b2 = int(m.group(1)), int(m.group(2) or m.group(1)), m.group(3), int(m.group(4)), int(m.group(5) or m.group(4))
        if op == 'a': r.append((a1, a1, b1 - 1, b2))
        elif op == 'd': r.append((a1 - 1, a2, b1, b1))
        else: r.append((a1 - 1, a2, b1 - 1, b2))
    return r
def merge(base, ours, theirs):
    m = {}; bi = oi = 0
    for i1, i2, j1, j2 in ops(base, ours) + [(len(base), len(base), len(ours), len(ours))]:
        while bi < i1: m[bi] = oi; bi += 1; oi += 1
        bi, oi = i2, j2
    edits, conf = [], []
    for i1, i2, j1, j2 in ops(base, theirs):
        if i2 > i1:
            idx = [m.get(i) for i in range(i1, i2)]
            if None in idx or idx != list(range(idx[0], idx[0] + len(idx))): conf.append((i1, theirs[j1:j2])); continue
            edits.append((idx[0], idx[-1] + 1, theirs[j1:j2]))
        else:
            a, b = m.get(i1 - 1), m.get(i1)
            if a is None or b is None or b != a + 1: conf.append((i1, theirs[j1:j2])); continue
            edits.append((b, b, theirs[j1:j2]))
    res = list(ours)
    for s, e, new in sorted(edits, key=lambda x: (x[0], x[1]), reverse=True): res[s:e] = new
    return res, len(edits), conf
# SI prose known from the NEW vanilla (what the player's files hold)
known = set(); dic = {}
for d in (m2, s2):
    for root, ds, fs in os.walk(d):
        for f in fs:
            if f.endswith('.xml'): prose_strings(parse(open(os.path.join(root, f), 'rb').read().decode('utf-8')), known)
for v in known: dic[fnv64(v)] = v
dic1 = {}
for d in (m1, s1):
    for root, ds, fs in os.walk(d):
        for f in fs:
            if f.endswith('.xml'):
                for v in prose_strings(parse(open(os.path.join(root, f), 'rb').read().decode('utf-8')), set()): dic1[fnv64(v)] = v
def ship_line(l):
    def P(raw):   # raw = escaped value as it stands in the canonical line
        v = unesc(raw)
        if not prose(v): return raw
        return (MASK + fnv64(v)) if v in known else raw
    s = l.lstrip('\t'); ind = l[:len(l) - len(s)]
    if s.startswith('<!--'): return ind + '<!--' + P(s[4:-3]) + '-->'
    if not s.startswith('<'): return ind + P(s)
    def ra(mm): return '="' + P(mm.group(1)) + '"'
    mm = re.match(r'^(<[^>]*>)(.*)(</[^>]+>)$', s)
    if mm and not mm.group(1).endswith('/>'): return ind + A_RX.sub(ra, mm.group(1)) + P(mm.group(2)) + mm.group(3)
    return ind + A_RX.sub(ra, s)
# old patch sections, verbatim
raw = open(oldp, encoding='utf-8').read().split('\n'); sections = []; cur = None
for l in raw[1:]:
    if l.startswith('FILE\t'): cur = [l]; sections.append(cur)
    elif l == 'END': break
    elif cur is not None: cur.append(l)
parsed = {(a, i): h for a, i, h in read_patches(oldp)}
out = [raw[0]]; report = []; miss = [0]
for sec in sections:
    _, arch, inner = sec[0].split('\t')
    v1 = os.path.join(s1 if arch == 'simatch.fmf' else m1, inner); v2 = os.path.join(s2 if arch == 'simatch.fmf' else m2, inner)
    if filecmp.cmp(v1, v2, shallow=False): out.extend(sec); continue
    base = L(v1); theirs = L(v2)
    ours, fails = apply_file(base, parsed[(arch, inner)], dic1, miss); assert not fails
    merged, napplied, conf = merge(base, ours, theirs)
    Vm = [mask_line(x) for x in theirs]; Om = [mask_line(x) for x in merged]; Os = [ship_line(x) for x in merged]
    oo = ops(Vm, Om)
    out.append(sec[0])
    for k, (i1, i2, j1, j2) in enumerate(oo):
        prev_end = oo[k-1][1] if k else 0; next_start = oo[k+1][0] if k + 1 < len(oo) else len(Vm)
        cb = min(C, i1 - prev_end); ca = min(C, next_start - i2)
        out.append(f'HUNK\t{i1}\t{cb}\t{i2 - i1}\t{ca}\t{j2 - j1}')
        out.extend(' ' + x for x in Vm[i1 - cb:i1]); out.extend('-' + x for x in Vm[i1:i2]); out.extend(' ' + x for x in Vm[i2:i2 + ca]); out.extend('+' + x for x in Os[j1:j2])
    # check: the new hunks on SI's new file give the merged lines exactly
    tmp = '\n'.join(out[out.index(sec[0]):]) ; 
    report.append((inner, napplied, conf, merged))
out.append('END')
open(outp, 'w', encoding='utf-8', newline='\n').write('\n'.join(out) + '\n')
# verify every section against SI's new files
ok = bad = 0; miss2 = [0]; want = {r[0]: r[3] for r in report}
for arch, inner, hunks in read_patches(outp):
    v2 = os.path.join(s2 if arch == 'simatch.fmf' else m2, inner); v1 = os.path.join(s1 if arch == 'simatch.fmf' else m1, inner)
    got, fails = apply_file(L(v2), hunks, dic, miss2)
    exp = want.get(inner) or apply_file(L(v1), parsed[(arch, inner)], dic1, miss)[0]
    if got == exp and not fails: ok += 1
    else: bad += 1; print('MISMATCH', inner, fails)
for inner, n, conf, _ in report:
    print(f'  merged {os.path.basename(inner)}: {n} SI changes taken, {len(conf)} kept ours' + ''.join(f'\n     ours kept over SI at base line {i+1}: {t[0].strip()[:110] if t else "(deleted)"}' for i, t in conf))
print(f'{len(sections)} files; {len(report)} merged; verified {ok} ok, {bad} bad; unresolved SI references {miss2[0]}')
