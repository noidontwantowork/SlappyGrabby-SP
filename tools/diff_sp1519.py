#!/usr/bin/env python3
"""对比两份源码目录（忽略纯汉化差异：字符串正文与行内注释），列出代码级差异。
用法: python diff_sp1519.py <plain_dir> <sp_dir> [文件名过滤]"""
import os
import re
import sys
import difflib


def norm(line: str) -> str:
    out = []
    i = 0
    n = len(line)
    in_str = False
    interp = 0
    esc = False
    while i < n:
        ch = line[i]
        if in_str:
            if esc:
                esc = False
                out.append('#' if interp == 0 else ch)
            elif ch == '\\':
                esc = True
                out.append('#')
            elif interp == 0 and ch == '"':
                in_str = False
                out.append(ch)
            elif ch == '{':
                if i + 1 < n and line[i + 1] == '{' and interp == 0:
                    i += 1
                    out.append('#')
                elif interp == 0:
                    interp += 1
                    out.append('{')
                else:
                    interp += 1
                    out.append(ch)
            elif ch == '}' and interp > 0:
                interp -= 1
                out.append('}')
            elif interp > 0:
                out.append(ch)
            else:
                out.append('#')
        else:
            if ch == '/' and i + 1 < n and line[i + 1] == '/':
                break
            if ch == '"':
                in_str = True
            out.append(ch)
        i += 1
    return ''.join(out).rstrip()


def main():
    plain, sp = sys.argv[1], sys.argv[2]
    only = sys.argv[3] if len(sys.argv) > 3 else None
    files = sorted(f for f in os.listdir(plain) if f.endswith('.cs'))
    tot = 0
    summary = []
    for f in files:
        bpath = os.path.join(sp, f)
        if not os.path.exists(bpath):
            continue
        a = open(os.path.join(plain, f), encoding='utf-8-sig').read().splitlines()
        b = open(bpath, encoding='utf-8-sig').read().splitlines()
        na = [norm(x) for x in a]
        nb = [norm(x) for x in b]
        if na == nb:
            continue
        changes = [(tag, i1, i2, j1, j2)
                   for tag, i1, i2, j1, j2 in difflib.SequenceMatcher(None, na, nb, autojunk=False).get_opcodes()
                   if tag != 'equal']
        if not changes:
            continue
        summary.append((f, len(changes)))
        if only and only.lower() not in f.lower():
            continue
        print(f'===== {f} : {len(changes)} 处代码级差异 =====')
        for tag, i1, i2, j1, j2 in changes:
            print(f'  @@ {tag} 原 {i1+1}-{i2} -> SP {j1+1}-{j2}')
            for x in a[i1:i2]:
                print(f'    - {x.strip()[:220]}')
            for x in b[j1:j2]:
                print(f'    + {x.strip()[:220]}')
        tot += len(changes)
    print('\n--- 汇总 ---')
    for f, c in summary:
        print(f'{c:4d}  {f}')
    print(f'TOTAL code-level changes: {tot}')


if __name__ == '__main__':
    main()
