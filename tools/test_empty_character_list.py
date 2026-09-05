# -*- coding: utf-8 -*-
from pathlib import Path
import re

# Static regression: the V25 empty-account path must call the 3491-byte template,
# not send the old 19-byte fallback packet.
source=Path(__file__).resolve().parents[1]/'GS'/'RxjhServer'/'Players.cs'
t=source.read_text(encoding='utf-8',errors='replace')
needle='byte[] emptyList = BuildV24CharacterListTemplate(Converter.hexStringToByte(hex));'
assert needle in t
assert 'base.Client.Send(emptyList, emptyList.Length);' in t
print('empty V25 character-list path PASS')
