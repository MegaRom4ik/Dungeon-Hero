#!/usr/bin/env python3
"""Package standalone players, preserving executable bits and signing macOS outside iCloud."""
from pathlib import Path
import argparse, hashlib, shutil, subprocess, tempfile, zipfile
parser=argparse.ArgumentParser()
parser.add_argument('build_root', type=Path)
parser.add_argument('--version',default='0.3.3')
args=parser.parse_args();root=args.build_root.resolve()
controls='''DUNGEO HERO — версия {version}

Сюжетная кампания и две концовки.
В главном меню выберите «Новая игра», затем сложность.

A / D или стрелки — движение
Space — прыжок
J или левая кнопка мыши — меч
H — выпить зелье
E — взаимодействие, следующая реплика
Tab — дневник (в главах, где он доступен)
1 / 2 — варианты выбора у лодочника
Esc — пауза
Удерживать Space — пропуск кат-сцены с Редклиффом
Список клавиш также доступен в меню «Управление».

После завершения главы герой автоматически переходит в следующую локацию.
Оставшиеся зелья переходят вместе с героем.
После победы над Редклиффом подберите ключ клавишей E.

Игра автоматически сохраняется в начале каждой главы и перед финальным выбором.
После выхода выберите «Продолжить» в главном меню. Если вышли посреди главы, она начнётся заново.
Новая игра заменяет предыдущее сохранение.
'''.format(version=args.version)
archives=[]
with tempfile.TemporaryDirectory(prefix='dungeo-players-') as tmp:
 for platform in ['macOS','Windows']:
  src=root/platform
  if not src.exists():raise SystemExit('Missing build: '+str(src))
  stage=Path(tmp)/('Dungeo Hero '+platform)
  shutil.copytree(src,stage,copy_function=shutil.copyfile)
  # copyfile avoids cloud extended attributes; retain executable modes separately.
  for p in src.rglob('*'):
   if p.is_file(): (stage/p.relative_to(src)).chmod(p.stat().st_mode & 0o777)
  start=('Mac: macOS 13+, Apple Silicon или Intel. Откройте Dungeo Hero.app.\n'
         if platform=='macOS' else
         'Windows x64: распакуйте весь ZIP в папку и откройте Dungeo Hero.exe.\nВсе папки и DLL рядом с EXE должны остаться на месте.\n')
  (stage/'НАЧНИТЕ ЗДЕСЬ.txt').write_text(start+'\n'+controls,encoding='utf-8-sig')
  if platform=='macOS':
   app=stage/'Dungeo Hero.app'
   subprocess.run(['xattr','-cr',str(app)],check=True)
   subprocess.run(['codesign','--force','--deep','--sign','-',str(app)],check=True)
   subprocess.run(['codesign','--verify','--deep','--strict',str(app)],check=True)
  archive=root/('Dungeo-Hero-'+args.version+'-'+platform+(' universal' if platform=='macOS' else '-x64')+'.zip')
  archive=archive.with_name(archive.name.replace(' universal','-universal'))
  with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
   for p in sorted(stage.rglob('*')):
    if p.is_file() and not p.name.startswith('._') and p.name!='.DS_Store':z.write(p,p.relative_to(stage.parent))
  with zipfile.ZipFile(archive) as z:
   if z.testzip():raise RuntimeError('ZIP integrity failed')
  archives.append(archive)
  print(archive.name,round(archive.stat().st_size/1024**2,1),'MiB')
(root/'SHA256SUMS.txt').write_text(''.join(hashlib.sha256(p.read_bytes()).hexdigest()+'  '+p.name+'\n' for p in archives))
