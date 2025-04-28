#/bin/bash

echo "Enter name (e.g. 0_first_playable_demo):"
read name

rm -rf bin/Release

dotnet publish -c Release -r win-x64 /p:PublishSingleFile=true --self-contained

# Propagate Content files (such as map, fonts etc) not using MGCB to the Release folder
cp -r Content/* bin/Release/net8.0/win-x64/publish/Content/

rm -rf /tmp/$name
cp -r bin/Release/net8.0/win-x64/publish /tmp/$name
cp ../README.md /tmp/$name

rm -f /tmp/$name.zip

(cd /tmp && zip -r $name.zip $name)

mkdir -p ../assignments/releases
cp /tmp/$name.zip ../assignments/releases/$name.zip
