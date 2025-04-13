<?xml version="1.0" encoding="UTF-8"?>
<tileset version="1.10" tiledversion="1.11.2" name="tiles" tilewidth="32" tileheight="32" tilecount="100" columns="5">
 <image source="tilesheet.png" width="160" height="640"/>
 <tile id="4">
  <properties>
   <property name="Name" value="water"/>
   <property name="Solid" type="bool" value="false"/>
  </properties>
 </tile>
 <tile id="9">
  <properties>
   <property name="Name" value="path"/>
   <property name="Solid" type="bool" value="true"/>
  </properties>
 </tile>
 <tile id="25">
  <animation>
   <frame tileid="25" duration="1000"/>
   <frame tileid="26" duration="1000"/>
   <frame tileid="27" duration="1000"/>
  </animation>
 </tile>
</tileset>
