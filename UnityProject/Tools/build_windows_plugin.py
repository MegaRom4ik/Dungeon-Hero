#!/usr/bin/env python3
"""Cross-compile the Windows x64 plugin on macOS with MinGW-w64 (brew install mingw-w64)."""
from pathlib import Path
import shutil, subprocess
root=Path(__file__).resolve().parents[1]
compiler=shutil.which('x86_64-w64-mingw32-g++')
if not compiler: raise SystemExit('Install mingw-w64 first.')
out=root/'Assets/Plugins/Windows/x86_64/dungeo_native_v5.dll'
out.parent.mkdir(parents=True, exist_ok=True)
subprocess.run([compiler,'-std=c++17','-O2','-Wall','-Wextra','-shared','-static',
    '-static-libgcc','-static-libstdc++','-DDH_EXPORTS','-I'+str(root/'Native/include'),
    str(root/'Native/src/Core.cpp'),str(root/'Native/src/Bridge.cpp'),'-o',str(out)],check=True)
print('Built:',out)
