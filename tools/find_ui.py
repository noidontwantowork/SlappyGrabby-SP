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
for a, b in read_tsv(os.path.join(Z, 'zh.tsv')):
    known.add(a[1:-1] if a.startswith('"') else a)

CJK = re.compile(r'[\u4e00-\u9fff]')
LIT = re.compile(r'"(?:[^"\\\n]|\\.)*"')
UI = re.compile(r'(SetTooltip|TextUnformatted|TextDisabled|TextColored|TextWrapped|Text\(|Button\(|SmallButton|Selectable|Checkbox|MenuItem|BeginCombo|Slider\w*\(|InputText|InputFloat|InputInt|RadioButton|BeginChild|BeginPopup|BeginTabItem|Tip\(|Row\(|KeyRow|SectionBar|CloneSay|Chat\.Print|Say\(|Print\(|TextTile|TableSetupColumn|CollapsingHeader|SeparatorText)')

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
            if not UI.search(line):
                continue
            for m in LIT.finditer(line):
                s = m.group(0)
                body = s[1:-1]
                if CJK.search(body) or body in known:
                    continue
                if not re.search(r'[A-Za-z]{2,}', body):
                    continue
                if body.startswith('##') or body.startswith('###'):
                    continue
                out.append((fn, ln, body))
for fn, ln, body in out:
    print('%s:%d\t%s' % (fn, ln, body))
print('total', len(out))
