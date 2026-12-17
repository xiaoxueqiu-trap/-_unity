import uuid

CS = r'Assets\Resources\脚本\UnitScript.cs'
META = CS + '.meta'

# 统一成 UTF-8 BOM + CRLF
raw = open(CS, 'rb').read()
text = raw.decode('utf-8-sig').replace('\r\n', '\n').replace('\n', '\r\n')
open(CS, 'wb').write(b'\xef\xbb\xbf' + text.encode('utf-8'))
print('cs ok, lines', len(text.split('\r\n')))

guid = uuid.uuid4().hex
meta = ('fileFormatVersion: 2\n'
        'guid: %s\n'
        'MonoImporter:\n'
        '  externalObjects: {}\n'
        '  serializedVersion: 2\n'
        '  defaultReferences: []\n'
        '  executionOrder: 0\n'
        '  icon: {instanceID: 0}\n'
        '  userData: \n'
        '  assetBundleName: \n'
        '  assetBundleVariant: \n' % guid)
open(META, 'w', encoding='utf-8', newline='\n').write(meta)
print('guid:', guid)
print(open(META, encoding='utf-8').read())
