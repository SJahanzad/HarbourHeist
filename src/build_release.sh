#/bin/bash

echo "Enter name (e.g. 0_first_playable_demo):"
read name

dotnet publish -c Release -r win-x64 /p:PublishSingleFile=true --self-contained

rm -rf /tmp/$name
cp -r bin/Release /tmp/$name
cp ../README.md /tmp/$name

rm -f /tmp/$name.zip

(cd /tmp && zip -r $name.zip $name)

mkdir -p ../assignments/releases
cp /tmp/$name.zip ../assignments/releases/$name.zip
