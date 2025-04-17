<?xml version="1.0" encoding="UTF-8"?>
<tileset version="1.10" tiledversion="1.11.2" name="tiles" tilewidth="32" tileheight="32" tilecount="400" columns="10">
 <image source="tilesheet.png" width="320" height="1280"/>
 <tile id="4">
  <properties>
   <property name="Name" value="water"/>
   <property name="Solid" type="bool" value="false"/>
  </properties>
 </tile>
 <tile id="14">
  <properties>
   <property name="Name" value="path"/>
   <property name="Solid" type="bool" value="true"/>
  </properties>
 </tile>
 <tile id="50">
  <animation>
   <frame tileid="50" duration="1000"/>
   <frame tileid="51" duration="1000"/>
   <frame tileid="52" duration="1000"/>
  </animation>
 </tile>
</tileset>
