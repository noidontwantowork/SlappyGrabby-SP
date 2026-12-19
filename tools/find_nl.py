# -*- coding: utf-8 -*-
import os, re, sys
HERE = os.path.dirname(os.path.abspath(__file__))
Z = os.path.join(HERE, '..', 'zhloc')
SRC = os.path.join(HERE, '..', 'GrabbySlappy', 'GrabbySlappy')

def read_tsv(p):
    out = []
    with open(p, encoding='utf-8') as f:
        for line in f:
            line = line.rstrip('\n')
            if '\t' in line:
                a, b = line.split('\t', 1)
                out.append((a.strip(), b.strip()))
    return out

known = set()
for n in ['zh.tsv']:
    for a, b in read_tsv(os.path.join(Z, n)):
        known.add(a[1:-1] if a.startswith('"') else a)

CJK = re.compile(r'[\u4e00-\u9fff]')
LIT = re.compile(r'"(?:[^"\\\n]|\\.)*"')
out = []
for root, dirs, files in os.walk(SRC):
    dirs[:] = [d for d in dirs if d not in ('obj', 'bin')]
    for fn in sorted(files):
        if not fn.endswith('.cs'):
            continue
        p = os.path.join(root, fn)
        with open(p, encoding='utf-8') as f:
            txt = f.read()
        for ln, line in enumerate(txt.split('\n'), 1):
            for m in LIT.finditer(line):
                s = m.group(0)
                body = s[1:-1]
                if '\\n' in body and not CJK.search(body) and body not in known:
                    # check UI-ish
                    if any(k in line for k in ('Tooltip', 'Text', 'Button', 'Selectable', 'Tip(', 'Checkbox', 'Row(', 'Label', 'Slider', 'Combo', 'KeyRow')):
                        out.append((fn, ln, s))
for fn, ln, s in out:
    print('%s:%d\t%s' % (fn, ln, s))
print('total', len(out))
