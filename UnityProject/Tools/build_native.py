#!/usr/bin/env python3
"""Build and test the C++ plugin, then install it into the Unity project."""
from pathlib import Path
import argparse, platform, shutil, subprocess, sys
parser=argparse.ArgumentParser()
parser.add_argument('--sdk', help='Optional compatible macOS SDK path')
args=parser.parse_args()
root=Path(__file__).resolve().parents[1]
build=root/'Native'/'build'
command=['cmake','-S',str(root/'Native'),'-B',str(build),'-DCMAKE_BUILD_TYPE=Release']
if platform.system()=='Darwin':
    command += ['-DCMAKE_OSX_ARCHITECTURES=arm64;x86_64','-DCMAKE_OSX_DEPLOYMENT_TARGET=13.0']
    if args.sdk: command += ['-DCMAKE_OSX_SYSROOT='+args.sdk]
subprocess.run(command,check=True)
subprocess.run(['cmake','--build',str(build),'--config','Release','--parallel','2'],check=True)
subprocess.run(['ctest','--test-dir',str(build),'-C','Release','--output-on-failure'],check=True)
if platform.system()=='Darwin':
    source=build/'libdungeo_native.dylib';dest=root/'Assets'/'Plugins'/'macOS'/'libdungeo_native_v5.dylib'
elif platform.system()=='Windows':
    source=build/'Release'/'dungeo_native.dll'
    if not source.exists(): source=build/'dungeo_native.dll'
    dest=root/'Assets'/'Plugins'/'Windows'/'x86_64'/'dungeo_native_v5.dll'
else: sys.exit('This prototype packages macOS and Windows plugins only.')
dest.parent.mkdir(parents=True,exist_ok=True)
shutil.copyfile(source,dest)
if platform.system()=='Darwin':
    subprocess.run(['install_name_tool','-id','@rpath/libdungeo_native_v5.dylib',str(dest)],check=True)
    subprocess.run(['codesign','--force','--sign','-',str(dest)],check=True)
print('Installed:',dest)
