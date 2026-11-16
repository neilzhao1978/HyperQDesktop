"""HyperQ 新引擎：由心电文件生成原软件格式的 `_bsp`。

    python analyze A.XML a_bsp

输入：Edan XML（静息或运动，按 exerciseTime 自动判断），或 Schiller 元数据 XML（静息，同名 .ful 放在旁边）。
配置：默认值（analyze/config.py，即现版本原软件的取值）。
"""

from __future__ import annotations

import os
import sys
import time

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))          # 让 `import analyze` 可用
sys.path.insert(1, HERE)                           # 运行包：pyhq 在 analyze/ 下

from analyze import bspfile                        # noqa: E402
from analyze.analyze import analyze               # noqa: E402


def main(argv=None) -> int:
    args = sys.argv[1:] if argv is None else argv
    if len(args) != 2:
        print(__doc__.strip())
        return 2
    src, out = args
    t0 = time.time()
    doc = analyze(src)
    bspfile.write(doc, out)
    print("%s → %s（%s，%.1f 秒）" % (src, out, doc.test_type, time.time() - t0))
    return 0


if __name__ == "__main__":
    sys.exit(main())
