import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { RGBELoader } from 'three/addons/loaders/RGBELoader.js';
import { ASSETS } from './assets.js';

const scene = new THREE.Scene();
scene.background = new THREE.Color(0x9bb8ce);
scene.fog = new THREE.Fog(0x9bb8ce, 115, 360);
const camera = new THREE.PerspectiveCamera(62, innerWidth / innerHeight, 0.1, 650);
const renderer = new THREE.WebGLRenderer({antialias:true, powerPreference:'high-performance'});
renderer.setPixelRatio(Math.min(devicePixelRatio, 1.25));
renderer.setSize(innerWidth, innerHeight);
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;
renderer.outputColorSpace = THREE.SRGBColorSpace;
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1.12;
document.querySelector('#game').prepend(renderer.domElement);

scene.add(new THREE.HemisphereLight(0xdceeff,0x41503a,2.0));
const sun = new THREE.DirectionalLight(0xffedcf,3.0);
sun.position.set(-85,125,65); sun.castShadow=true;
sun.shadow.mapSize.set(1024,1024);
sun.shadow.camera.left=-145;sun.shadow.camera.right=145;sun.shadow.camera.top=145;sun.shadow.camera.bottom=-145;
scene.add(sun);
const pmrem = new THREE.PMREMGenerator(renderer);
pmrem.compileEquirectangularShader();
new RGBELoader().load(ASSETS.environment.hdri, hdr => {
  const env = pmrem.fromEquirectangular(hdr).texture;
  scene.environment = env;
  scene.environmentIntensity = 0.85;
  hdr.dispose();
  pmrem.dispose();
}, undefined, () => pmrem.dispose());

const mat=(color,roughness=.85)=>new THREE.MeshStandardMaterial({color,roughness});
function addInstanced(geometry,material,items,{castShadow=false,receiveShadow=false}={}){
 if(!items.length)return null;
 const mesh=new THREE.InstancedMesh(geometry,material,items.length);
 const temp=new THREE.Object3D();
 items.forEach((item,index)=>{
  temp.position.copy(item.position);
  temp.rotation.set(item.rotationX||0,item.rotationY||0,item.rotationZ||0);
  if(item.scale)temp.scale.copy(item.scale);else temp.scale.set(1,1,1);
  temp.updateMatrix();mesh.setMatrixAt(index,temp.matrix);
 });
 mesh.instanceMatrix.needsUpdate=true;mesh.castShadow=castShadow;mesh.receiveShadow=receiveShadow;scene.add(mesh);return mesh;
}
const grass=mat(0x3e6536), asphalt=mat(0x252a30), curbRed=mat(0xd83a32), curbWhite=mat(0xe2e4e4), rail=mat(0x9da9b3,.55);
const ground=new THREE.Mesh(new THREE.PlaneGeometry(900,900),grass);ground.rotation.x=-Math.PI/2;ground.position.y=-.16;ground.receiveShadow=true;scene.add(ground);

const RX=82,RZ=53,ROAD=15,SEG=220;
function ovalPoint(a,offset=0){const x=RX*Math.cos(a),z=RZ*Math.sin(a);const n=new THREE.Vector3(Math.cos(a)/RX,0,Math.sin(a)/RZ).normalize();return new THREE.Vector3(x,0,z).addScaledVector(n,offset)}
function makeRing(innerX,innerZ,outerX,outerZ,y,material){
 const verts=[],uvs=[],indices=[];for(let i=0;i<=SEG;i++){const a=i/SEG*Math.PI*2;verts.push(Math.cos(a)*innerX,y,Math.sin(a)*innerZ,Math.cos(a)*outerX,y,Math.sin(a)*outerZ);uvs.push(i/SEG*18,0,i/SEG*18,1);if(i<SEG){let k=i*2;indices.push(k,k+1,k+2,k+1,k+3,k+2)}}
 const g=new THREE.BufferGeometry();g.setAttribute('position',new THREE.Float32BufferAttribute(verts,3));g.setAttribute('uv',new THREE.Float32BufferAttribute(uvs,2));g.setIndex(indices);g.computeVertexNormals();const m=new THREE.Mesh(g,material);m.receiveShadow=true;scene.add(m);return m;
}
const roadMesh=makeRing(RX-ROAD/2,RZ-ROAD/2,RX+ROAD/2,RZ+ROAD/2,0,asphalt);
makeRing(RX-ROAD/2+0.35,RZ-ROAD/2+0.35,RX-ROAD/2+0.62,RZ-ROAD/2+0.62,.035,curbWhite);
makeRing(RX+ROAD/2-0.62,RZ+ROAD/2-0.62,RX+ROAD/2-0.35,RZ+ROAD/2-0.35,.035,curbRed);
const texLoader=new THREE.TextureLoader();
const asphaltBase=texLoader.load(ASSETS.asphalt.diffuse);
asphaltBase.colorSpace=THREE.SRGBColorSpace;asphaltBase.wrapS=THREE.RepeatWrapping;asphaltBase.wrapT=THREE.RepeatWrapping;asphaltBase.repeat.set(1,1);
const asphaltNormal=texLoader.load(ASSETS.asphalt.normal);asphaltNormal.wrapS=THREE.RepeatWrapping;asphaltNormal.wrapT=THREE.RepeatWrapping;
const asphaltRough=texLoader.load(ASSETS.asphalt.roughness);asphaltRough.wrapS=THREE.RepeatWrapping;asphaltRough.wrapT=THREE.RepeatWrapping;
const asphaltAO=texLoader.load(ASSETS.asphalt.ambientOcclusion);
asphaltAO.wrapS=THREE.RepeatWrapping;asphaltAO.wrapT=THREE.RepeatWrapping;
asphaltAO.repeat.set(1,1);asphaltBase.repeat.set(1,1);asphaltNormal.repeat.set(1,1);asphaltRough.repeat.set(1,1);
roadMesh.geometry.setAttribute('uv2', roadMesh.geometry.getAttribute('uv'));
asphalt.map=asphaltBase;asphalt.normalMap=asphaltNormal;asphalt.roughnessMap=asphaltRough;asphalt.aoMap=asphaltAO;
asphalt.normalScale.set(.5,.5);asphalt.aoMapIntensity=.55;asphalt.needsUpdate=true;roadMesh.material=asphalt;
// Lane markings: one draw call for the full dashed center line.
const laneMat=mat(0xd7d7c8),laneGeo=new THREE.BoxGeometry(2.3,.045,.16),laneItems=[];
for(let i=0;i<SEG;i+=2){const a=i/SEG*Math.PI*2,p=ovalPoint(a,0),q=ovalPoint(a+.006,0),t=q.clone().sub(p).normalize();p.y=.045;laneItems.push({position:p,rotationY:-Math.atan2(t.z,t.x)});}
addInstanced(laneGeo,laneMat,laneItems);
// Guardrail supports and beams are batched into two instanced meshes.
const railPostItems=[],railBeamItems=[],railPostGeo=new THREE.BoxGeometry(.28,1.35,.28),railBeamGeo=new THREE.BoxGeometry(3.2,.28,.2);
for(let i=0;i<SEG;i++){const a=i/SEG*Math.PI*2,p=ovalPoint(a,ROAD/2+3.1),q=ovalPoint(a+.025,ROAD/2+3.1),d=q.distanceTo(p);p.y=.7;railPostItems.push({position:p});if(i%2===0){const beamPos=p.clone();beamPos.y=1.1;railBeamItems.push({position:beamPos,rotationY:-Math.atan2(q.z-p.z,q.x-p.x),scale:new THREE.Vector3(d*1.25/3.2,1,1)});}}
addInstanced(railPostGeo,rail,railPostItems);addInstanced(railBeamGeo,rail,railBeamItems);
// Lamp posts, arms and fixtures are instanced separately to reduce draw calls.
const lampPoleItems=[],lampArmItems=[],lampFixtureItems=[];
for(let i=0;i<18;i++){const a=i/18*Math.PI*2,p=ovalPoint(a,ROAD/2+9);lampPoleItems.push({position:new THREE.Vector3(p.x,3.5,p.z)});lampArmItems.push({position:new THREE.Vector3(p.x,6.9,p.z)});lampFixtureItems.push({position:new THREE.Vector3(p.x,6.8,p.z)});}
addInstanced(new THREE.CylinderGeometry(.08,.13,7,8),rail,lampPoleItems);
addInstanced(new THREE.BoxGeometry(1.3,.1,.12),rail,lampArmItems);
addInstanced(new THREE.BoxGeometry(.6,.15,.5),mat(0xffe2a0,.35),lampFixtureItems);
// Start gantry.
const gateMat=mat(0xe5e8ea,.45),red=mat(0xd92f2b,.45);
for(const x of [-9,9]){const post=new THREE.Mesh(new THREE.BoxGeometry(.65,5,.65),gateMat);post.position.set(RX+x,2.5,0);post.castShadow=true;scene.add(post)}
const beam=new THREE.Mesh(new THREE.BoxGeometry(19,.65,.8),red);beam.position.set(RX,5,0);scene.add(beam);
const sign=new THREE.Mesh(new THREE.BoxGeometry(7,1.1,.2),mat(0x111923));sign.position.set(RX,5.8,0);scene.add(sign);


/* Circuit upgrade: striped kerbs, grandstands and pit complex. */
const kerbRed=mat(0xd52b2b,.72),kerbWhite=mat(0xf0f0eb,.72);
const kerbRedItems=[],kerbWhiteItems=[],kerbGeo=new THREE.BoxGeometry(2.15,.16,.92);
for(let i=0;i<SEG;i+=3){
  const a=i/SEG*Math.PI*2,p=ovalPoint(a,0),q=ovalPoint(a+.006,0),t=q.clone().sub(p).normalize(),angle=-Math.atan2(t.z,t.x);
  for(const side of [-1,1]){const k=ovalPoint(a,side*(ROAD/2-.48));k.y=.11;const item={position:k,rotationY:angle};(Math.floor(i/3)%2===0?kerbRedItems:kerbWhiteItems).push(item);}
}
addInstanced(kerbGeo,kerbRed,kerbRedItems,{receiveShadow:true});addInstanced(kerbGeo,kerbWhite,kerbWhiteItems,{receiveShadow:true});
// Modern pit building, garage bays and glass race-control level.
const concrete=mat(0x9da8ae,.72),darkGlass=new THREE.MeshStandardMaterial({color:0x183044,metalness:.35,roughness:.18}),roofMat=mat(0x303a43,.5);
const pit=new THREE.Group();pit.position.set(119,0,-3);scene.add(pit);
const pitBase=new THREE.Mesh(new THREE.BoxGeometry(29,6.8,42),concrete);pitBase.position.y=3.4;pitBase.castShadow=true;pitBase.receiveShadow=true;pit.add(pitBase);
const pitRoof=new THREE.Mesh(new THREE.BoxGeometry(31,.7,44),roofMat);pitRoof.position.y=7.1;pitRoof.castShadow=true;pit.add(pitRoof);
const glassBand=new THREE.Mesh(new THREE.BoxGeometry(29,1.5,40.5),darkGlass);glassBand.position.set(-.15,5.45,0);pit.add(glassBand);
for(let i=0;i<6;i++){
  const door=new THREE.Mesh(new THREE.BoxGeometry(.12,3.7,5.5),darkGlass);
  door.position.set(-14.58,2.05,-16+i*6.4);pit.add(door);
  const stripe=new THREE.Mesh(new THREE.BoxGeometry(.18,.32,5.5),i%2?kerbWhite:kerbRed);
  stripe.position.set(-14.5,4.1,-16+i*6.4);pit.add(stripe);
}
const pitSign=new THREE.Mesh(new THREE.BoxGeometry(.25,1.3,18),red);pitSign.position.set(-14.9,6.1,0);pit.add(pitSign);
// Two spectator grandstands with tiered seating and canopy roofs.
function grandstand(z){
 const g=new THREE.Group();g.position.set(-8,0,z);scene.add(g);
 const base=new THREE.Mesh(new THREE.BoxGeometry(78,2.1,12),concrete);base.position.set(0,1,0);base.castShadow=true;g.add(base);
 for(let row=0;row<7;row++){
   const seat=new THREE.Mesh(new THREE.BoxGeometry(74,.48,1.25),row%2?kerbRed:roofMat);
   seat.position.set(0,2.15+row*.48,-4.4+row*1.05);g.add(seat);
 }
 const roof=new THREE.Mesh(new THREE.BoxGeometry(82,.55,15),roofMat);roof.position.set(0,6.1,0);roof.castShadow=true;g.add(roof);
 for(const x of [-38,0,38]){
   const support=new THREE.Mesh(new THREE.BoxGeometry(.55,5.1,.55),rail);support.position.set(x,3.3,0);g.add(support);
 }
}
grandstand(-78);grandstand(78);
// Distant forest and paddock props are loaded from the Kenney asset pack below.


/* MRK Racing environment pass: proper runoff, track furniture, spectators and paddock detail. */
// Broad gravel runoff and a clean outer grass shoulder make the circuit read clearly.
const gravelMat=mat(0x9a927f,1),edgeGrass=mat(0x527746,1),whiteLine=mat(0xf1f1e9,.8);
makeRing(RX+ROAD/2+.7,RZ+ROAD/2+.7,RX+ROAD/2+9.8,RZ+ROAD/2+9.8,.012,gravelMat);
makeRing(RX+ROAD/2+9.9,RZ+ROAD/2+9.9,RX+ROAD/2+11.2,RZ+ROAD/2+11.2,.018,edgeGrass);
makeRing(RX-ROAD/2-.24,RZ-ROAD/2-.24,RX-ROAD/2-.05,RZ-ROAD/2-.05,.045,whiteLine);
makeRing(RX+ROAD/2+.05,RZ+ROAD/2+.05,RX+ROAD/2+.24,RZ+ROAD/2+.24,.045,whiteLine);

// Trackside sponsor panels, placed tangent to the circuit with alternating race colors.
const boardWhite=mat(0xf2f3ed,.55),boardRed=mat(0xd52d2d,.55),boardDark=mat(0x18232d,.55);
const boardRedItems=[],boardWhiteItems=[],boardDarkItems=[],boardStripeRedItems=[],boardStripeWhiteItems=[],boardLegItems=[];
for(let i=0;i<28;i++){
  const a=i/28*Math.PI*2,p=ovalPoint(a,ROAD/2+14.2),q=ovalPoint(a+.008,ROAD/2+14.2),t=q.clone().sub(p).normalize(),angle=-Math.atan2(t.z,t.x);
  const center=new THREE.Vector3(p.x,1.35,p.z),faceItem={position:center,rotationY:angle};
  (i%3===0?boardRedItems:(i%3===1?boardWhiteItems:boardDarkItems)).push(faceItem);
  const stripePos=center.clone();stripePos.y-=.48;(i%2?boardStripeRedItems:boardStripeWhiteItems).push({position:stripePos,rotationY:angle});
  for(const x of [-2.65,2.65]){const legPos=center.clone();legPos.x+=Math.cos(angle)*x;legPos.z-=Math.sin(angle)*x;legPos.y-=.95;boardLegItems.push({position:legPos,rotationY:angle});}
}
const boardGeo=new THREE.BoxGeometry(6.2,1.25,.18),stripeGeo=new THREE.BoxGeometry(6.2,.12,.2),legGeo=new THREE.BoxGeometry(.12,1.25,.12);
addInstanced(boardGeo,boardRed,boardRedItems);addInstanced(boardGeo,boardWhite,boardWhiteItems);addInstanced(boardGeo,boardDark,boardDarkItems);
addInstanced(stripeGeo,boardRed,boardStripeRedItems);addInstanced(stripeGeo,boardWhite,boardStripeWhiteItems);addInstanced(legGeo,rail,boardLegItems);

// Add a visible spectator crowd to both grandstands.
const crowdMats=[mat(0xd83b35,.8),mat(0xf0c64d,.8),mat(0x2f6ca6,.8),mat(0xe9ecef,.8),mat(0x222b35,.8),mat(0x45a06a,.8)];
const crowdItems=crowdMats.map(()=>[]),personGeo=new THREE.CylinderGeometry(.11,.14,1,5);
for(const zSide of [-1,1]){
  for(let row=0;row<6;row++){
    for(let i=0;i<48;i++){
      const x=-35+i*1.48+((row%2)*.35),z=zSide*(78-4.5+row*1.05),h=.32+((i*7+row*3)%5)*.045;
      const materialIndex=(i*3+row*5)%crowdMats.length;
      crowdItems[materialIndex].push({position:new THREE.Vector3(x,2.35+row*.48+h*.5,z),scale:new THREE.Vector3(1,h,1)});
    }
  }
}
crowdItems.forEach((items,index)=>addInstanced(personGeo,crowdMats[index],items));

// Pit-lane apron, parking bays and a compact race-control tower.
const pitApron=mat(0x454d54,.95),parkingLine=mat(0xe8e8df,.8);
const apron=new THREE.Mesh(new THREE.BoxGeometry(35,.08,52),pitApron);
apron.position.set(139,.02,-3);apron.receiveShadow=true;scene.add(apron);
for(let i=0;i<10;i++){
  const line=new THREE.Mesh(new THREE.BoxGeometry(.12,.035,7),parkingLine);
  line.position.set(125+i*3.1,.08,16);scene.add(line);
}
const tower=new THREE.Group();tower.position.set(137,0,-31);scene.add(tower);
const towerBase=new THREE.Mesh(new THREE.BoxGeometry(10,13,9),concrete);
towerBase.position.y=6.5;towerBase.castShadow=true;tower.add(towerBase);
const towerGlass=new THREE.Mesh(new THREE.BoxGeometry(10.1,2.6,9.1),darkGlass);
towerGlass.position.y=10.1;tower.add(towerGlass);
const towerRoof=new THREE.Mesh(new THREE.BoxGeometry(11,.55,10),roofMat);
towerRoof.position.y=13.25;tower.add(towerRoof);

// Soft white clouds add depth to the otherwise flat horizon.
const cloudMat=new THREE.MeshStandardMaterial({color:0xf4f6f7,roughness:1,transparent:true,opacity:.72});
for(let i=0;i<13;i++){
  const a=i/13*Math.PI*2;
  const cloud=new THREE.Group();
  const p=new THREE.Vector3(Math.cos(a)*(175+(i%3)*18),58+(i%4)*5,Math.sin(a)*(150+(i%2)*24));
  cloud.position.copy(p);
  for(let j=0;j<4;j++){
    const puff=new THREE.Mesh(new THREE.SphereGeometry(5+(j%2)*1.5,9,7),cloudMat);
    puff.position.set((j-1.5)*4,(j%2)*1.2,(j%3)*1.6);
    puff.scale.y=.55;cloud.add(puff);
  }
  scene.add(cloud);
}

const debugStats=new URLSearchParams(location.search).has('debug')?document.createElement('div'):null;
let lastStatsUpdate=0;
if(debugStats){debugStats.id='render-stats';debugStats.style.cssText='position:absolute;z-index:6;left:8px;bottom:8px;padding:6px 9px;border-radius:6px;background:#06101ddd;color:#b9f6cf;font:11px monospace;pointer-events:none';debugStats.textContent='Render ölçümü hazırlanıyor';document.querySelector('#game').append(debugStats);}
const carRoot=new THREE.Group();scene.add(carRoot);
let carModel=null;
function fallbackCar(){
 const body=new THREE.Mesh(new THREE.BoxGeometry(2.05,.62,4.15),mat(0xc92327,.32));body.position.y=.75;body.castShadow=true;carRoot.add(body);
 const cabin=new THREE.Mesh(new THREE.BoxGeometry(1.52,.72,1.95),mat(0x172d40,.22));cabin.position.set(0,1.36,-.25);cabin.castShadow=true;carRoot.add(cabin);
 const wheelMat=mat(0x111318,.85),rimMat=mat(0xb8c2ca,.35);
 for(const x of [-1.05,1.05])for(const z of [-1.35,1.35]){const w=new THREE.Mesh(new THREE.CylinderGeometry(.42,.42,.28,16),wheelMat);w.rotation.z=Math.PI/2;w.position.set(x,.48,z);carRoot.add(w);const rim=new THREE.Mesh(new THREE.CylinderGeometry(.21,.21,.3,12),rimMat);rim.rotation.z=Math.PI/2;rim.position.copy(w.position);carRoot.add(rim)}
}
fallbackCar();
const loader=new GLTFLoader();
// Licensed CC0 assets sourced from public GitHub repositories.
const kenneyAssetRoot=ASSETS.scenery.base;
function loadKenneyScenery(file, placements, targetWidth){
 loader.load(kenneyAssetRoot+file,gltf=>{
  const source=gltf.scene;
  const bounds=new THREE.Box3().setFromObject(source);
  const size=bounds.getSize(new THREE.Vector3());
  const width=Math.max(size.x,size.z);
  if(width>0)source.scale.setScalar(targetWidth/width);
  source.updateMatrixWorld(true);
  for(const item of placements){
   const copy=source.clone(true);
   copy.position.set(item.x,0,item.z);
   copy.rotation.y=item.rotation||0;
   copy.traverse(o=>{if(o.isMesh){o.castShadow=true;o.receiveShadow=true}});
   scene.add(copy);
  }
 },undefined,()=>console.warn('Scenery asset failed to load:',file));
}
loadKenneyScenery(ASSETS.scenery.forest,[
 {x:-142,z:-126},{x:0,z:-158},{x:142,z:-126},
 {x:-142,z:126},{x:0,z:158},{x:142,z:126}
],42);
loadKenneyScenery(ASSETS.scenery.tents,[
 {x:151,z:-82,rotation:Math.PI/2},{x:151,z:82,rotation:-Math.PI/2}
],24);

const modelUrl=ASSETS.vehicle.model;
loader.load(modelUrl,gltf=>{
 const model=gltf.scene;
 // The CC0 Spectral GT model faces +X; rotate it to the game's +Z forward axis.
 model.rotation.y=-Math.PI/2;
 const box=new THREE.Box3().setFromObject(model);const size=box.getSize(new THREE.Vector3());
 model.scale.setScalar(4.15/Math.max(size.x,size.z));model.updateMatrixWorld(true);
 const scaledBox=new THREE.Box3().setFromObject(model);const center=scaledBox.getCenter(new THREE.Vector3());
 model.position.x-=center.x;model.position.z-=center.z;model.position.y-=scaledBox.min.y;
 model.traverse(o=>{if(o.isMesh){o.castShadow=true;o.receiveShadow=true}});
 carRoot.clear();carRoot.add(model);carModel=model;
},undefined,()=>{document.querySelector('#message').textContent='MRK RACING';});

const DRIVING = {
  acceleration: 19,
  coastingDrag: 1.8,
  aerodynamicDrag: 0.0028,
  brakingDeceleration: 30,
  maxSpeed: 58,
  reverseLimit: -12,\n  reverseAcceleration: 9,
  steeringAtLowSpeed: 1.05,
  steeringAtMaxSpeed: 0.48,
  lateralGrip: 7.5,
  offRoadGrip: 1.7,
  offRoadDrag: 8.5,
  offRoadSpeedLimit: 17
};
let speed=0,lateralSpeed=0,yaw=0,elapsed=0,last=performance.now(),running=false,raceStarted=false,finished=false,orbit=0,pitch=0.24,camDistance=10;
let lap=1,lastAngle=0,lapProgress=0,playerFinishedAt=null,playerFinishPosition=null,finishOrder=0;
const countdownEl=document.querySelector('#countdown');
const countdownNumber=document.querySelector('#countdown-number');
const finishScreen=document.querySelector('#finish-screen');
function startRace(){
 clearInterval(startRace.interval);speed=0;lateralSpeed=0;lap=1;elapsed=0;yaw=0;lastAngle=0;lapProgress=0;playerFinishedAt=null;playerFinishPosition=null;finishOrder=0;finished=false;raceStarted=false;running=false;
 Object.keys(keys).forEach(name=>keys[name]=false);
 rivals.forEach((rival,index)=>{rival.progress=-.48*(index+1);rival.phase=index*1.7;rival.lane=rival.homeLane;rival.targetLane=rival.homeLane;rival.finishedAt=null;rival.finishPosition=null;updateRivalPosition(rival)});
 carRoot.position.set(RX,0,0);carRoot.rotation.y=0;
 finishScreen.classList.add('hidden');countdownEl.classList.remove('hidden');
 let count=3;countdownNumber.textContent=String(count);document.querySelector('#result-position').textContent='';document.querySelector('#result-detail').textContent='';document.querySelector('#message').textContent='HAZIR OL';
 startRace.interval=setInterval(()=>{count--;if(count>0){countdownNumber.textContent=String(count)}else{clearInterval(startRace.interval);countdownEl.classList.add('hidden');raceStarted=true;running=true;last=performance.now();document.querySelector('#message').textContent='BAŞLA!'}},850);
}
const keys={left:false,right:false,gas:false,brake:false};
const activeControlPointers=new Map();
const setControl=(name,value)=>{if(name in keys)keys[name]=value};
const releaseControlPointer=pointerId=>{
 const name=activeControlPointers.get(pointerId);
 if(!name)return;
 activeControlPointers.delete(pointerId);
 const stillHeld=[...activeControlPointers.values()].includes(name);
 if(!stillHeld){setControl(name,false);document.querySelector('[data-control="'+name+'"]')?.classList.remove('active');}
};
document.querySelectorAll('[data-control]').forEach(button=>{
 const name=button.dataset.control;
 button.addEventListener('pointerdown',event=>{
  event.preventDefault();
  activeControlPointers.set(event.pointerId,name);
  setControl(name,true);button.classList.add('active');
  try{button.setPointerCapture(event.pointerId)}catch(_){}
 });
 button.addEventListener('contextmenu',event=>event.preventDefault());
 button.addEventListener('lostpointercapture',event=>releaseControlPointer(event.pointerId));
});
addEventListener('pointerup',event=>releaseControlPointer(event.pointerId));
addEventListener('pointercancel',event=>releaseControlPointer(event.pointerId));
addEventListener('blur',()=>{activeControlPointers.clear();Object.keys(keys).forEach(name=>setControl(name,false));document.querySelectorAll('[data-control]').forEach(button=>button.classList.remove('active'));});
document.addEventListener('visibilitychange',()=>{if(document.hidden){activeControlPointers.clear();Object.keys(keys).forEach(name=>setControl(name,false));document.querySelectorAll('[data-control]').forEach(button=>button.classList.remove('active'));}});
addEventListener('keydown',e=>{if(e.code==='ArrowLeft'||e.code==='KeyA')keys.left=true;if(e.code==='ArrowRight'||e.code==='KeyD')keys.right=true;if(e.code==='ArrowUp'||e.code==='KeyW')keys.gas=true;if(e.code==='ArrowDown'||e.code==='KeyS'||e.code==='Space')keys.brake=true});
addEventListener('keyup',e=>{if(e.code==='ArrowLeft'||e.code==='KeyA')keys.left=false;if(e.code==='ArrowRight'||e.code==='KeyD')keys.right=false;if(e.code==='ArrowUp'||e.code==='KeyW')keys.gas=false;if(e.code==='ArrowDown'||e.code==='KeyS'||e.code==='Space')keys.brake=false});
document.querySelector('#pause').onclick=()=>{running=false;document.querySelector('#pause-screen').classList.remove('hidden')};
document.querySelector('#resume').onclick=()=>{if(raceStarted&&!finished)running=true;last=performance.now();document.querySelector('#pause-screen').classList.add('hidden')};
document.querySelector('#restart').onclick=()=>{document.querySelector('#pause-screen').classList.add('hidden');startRace()};
document.querySelector('#race-again').onclick=()=>startRace();
document.querySelector('#camera').onclick=()=>{orbit=0;pitch=.24;camDistance=10};
carRoot.position.set(RX,0,0);

// Three lightweight opponents follow the oval racing line at different paces.
const rivalBodyGeometry=new THREE.BoxGeometry(1.82,.58,3.65);
const rivalCabinGeometry=new THREE.BoxGeometry(1.32,.58,1.55);
const rivalWheelGeometry=new THREE.CylinderGeometry(.34,.34,.24,10);
const rivalWheelMaterial=mat(0x111318,.88);
const rivalPaints=[0x1976d2,0xf0b429,0x21a179];
const rivals=rivalPaints.map((color,index)=>{
 const root=new THREE.Group();
 const paint=mat(color,.34),glass=mat(0x172b3c,.24);
 const body=new THREE.Mesh(rivalBodyGeometry,paint);body.position.y=.68;root.add(body);
 const cabin=new THREE.Mesh(rivalCabinGeometry,glass);cabin.position.set(0,1.18,-.18);root.add(cabin);
 for(const x of [-.91,.91])for(const z of [-1.12,1.12]){
  const wheel=new THREE.Mesh(rivalWheelGeometry,rivalWheelMaterial);
  wheel.rotation.z=Math.PI/2;wheel.position.set(x,.39,z);root.add(wheel);
 }
 root.traverse(o=>{if(o.isMesh){o.castShadow=false;o.receiveShadow=false}});
 scene.add(root);
 const rival={root,progress:-.48*(index+1),phase:index*1.7,pace:[.69,.74,.78][index],lane:(index-1)*2.1,homeLane:(index-1)*2.1,targetLane:(index-1)*2.1,finishedAt:null};
 updateRivalPosition(rival);
 return rival;
});
function updateRivalPosition(rival){
 const angle=rival.progress;
 const rx=RX+rival.lane,rz=RZ+rival.lane;
 rival.root.position.set(rx*Math.cos(angle),.04,rz*Math.sin(angle));
 const dx=-rx*Math.sin(angle),dz=rz*Math.cos(angle);
 rival.root.rotation.y=Math.atan2(dx,dz);
}
function wrapAngle(angle){
 while(angle>Math.PI)angle-=Math.PI*2;
 while(angle<-Math.PI)angle+=Math.PI*2;
 return angle;
}
function updateRivals(dt){
 const radius=(RX+RZ)*.5,lanes=[-4.8,-2.4,0,2.4,4.8];
 const playerAngle=Math.atan2(carRoot.position.z/RZ,carRoot.position.x/RX);
 const playerNorm=Math.sqrt((carRoot.position.x/RX)**2+(carRoot.position.z/RZ)**2);
 const playerLane=THREE.MathUtils.clamp((playerNorm-1)*radius,-6.5,6.5);
 const traffic=[...rivals.map(r=>({angle:r.progress,lane:r.lane,owner:r,pace:r.pace})),{angle:playerAngle,lane:playerLane,owner:null,pace:Math.abs(speed)/Math.max(DRIVING.maxSpeed,1)}];
 for(const rival of rivals){
  if(rival.finishedAt!==null)continue;
  rival.laneChangeCooldown=Math.max(0,(rival.laneChangeCooldown||0)-dt);
  const nearby=traffic.filter(car=>car.owner!==rival).map(car=>({...car,gap:wrapAngle(car.angle-rival.progress)*radius})).filter(car=>Math.abs(car.gap)<22);
  let nearestAhead=null,nearestGap=Infinity;
  for(const car of nearby)if(car.gap>0&&car.gap<nearestGap&&Math.abs(car.lane-rival.lane)<2.8){nearestAhead=car;nearestGap=car.gap;}
  const laneSafety=lane=>{
   let front=Infinity,rear=Infinity;
   for(const car of nearby){if(Math.abs(car.lane-lane)>2)continue;if(car.gap>=0)front=Math.min(front,car.gap);else rear=Math.min(rear,Math.abs(car.gap));}
   return {front,rear,safe:front>7.5&&rear>6.5};
  };
  const currentSafe=laneSafety(rival.lane);
  const wantsPass=!!nearestAhead&&nearestGap<14&&(nearestAhead.owner===null||nearestAhead.pace<rival.pace+.04);
  if(rival.laneChangeCooldown===0&&wantsPass){
   const candidates=lanes.map(lane=>({lane,...laneSafety(lane)})).filter(o=>o.safe&&Math.abs(o.lane-rival.lane)>1.2);
   candidates.sort((a,b)=>((Math.min(b.front,24)*.8+Math.min(b.rear,18)*.35-Math.abs(b.lane-rival.homeLane)*.22)-(Math.min(a.front,24)*.8+Math.min(a.rear,18)*.35-Math.abs(a.lane-rival.homeLane)*.22)));
   if(candidates.length){rival.targetLane=candidates[0].lane;rival.laneChangeCooldown=1.15;}
  }else if(!wantsPass&&rival.laneChangeCooldown===0&&laneSafety(rival.homeLane).safe){rival.targetLane=rival.homeLane;}
  if(!laneSafety(rival.targetLane).safe&&rival.targetLane!==rival.lane)rival.targetLane=rival.lane;
  rival.lane+=(rival.targetLane-rival.lane)*Math.min(1,dt*2.5);
  const gapToPlayer=lapProgress-rival.progress;
  const catchUp=THREE.MathUtils.clamp(gapToPlayer*.0035,-.035,.06);
  const passing=wantsPass&&Math.abs(rival.targetLane-rival.lane)>.25;
  const boxedIn=nearestAhead&&nearestGap<7.5&&!currentSafe.safe&&!passing;
  const pace=THREE.MathUtils.clamp(rival.pace+catchUp+Math.sin(elapsed*.17+rival.phase)*.006+(passing?.025:0),.58,.88);
  rival.progress+=pace*(boxedIn?.82:1)*dt;
  if(rival.progress>=Math.PI*6&&rival.finishedAt===null){rival.finishedAt=elapsed;rival.finishPosition=++finishOrder;}
  updateRivalPosition(rival);
 }
}
let drag=null;
const activePointers=new Map();
let pinchDistance=0;
renderer.domElement.addEventListener('pointerdown',e=>{
 if(e.clientY>innerHeight*.35){
  activePointers.set(e.pointerId,{x:e.clientX,y:e.clientY});
  if(activePointers.size===1)drag={x:e.clientX,y:e.clientY,id:e.pointerId};
  if(activePointers.size===2){const p=[...activePointers.values()];pinchDistance=Math.hypot(p[0].x-p[1].x,p[0].y-p[1].y);drag=null;}
 }
});
renderer.domElement.addEventListener('pointermove',e=>{
 if(!activePointers.has(e.pointerId))return;
 const previous=activePointers.get(e.pointerId);
 activePointers.set(e.pointerId,{x:e.clientX,y:e.clientY});
 if(activePointers.size>=2){
  const p=[...activePointers.values()];
  const nextDistance=Math.hypot(p[0].x-p[1].x,p[0].y-p[1].y);
  if(pinchDistance>0)camDistance=THREE.MathUtils.clamp(camDistance-(nextDistance-pinchDistance)*.018,6,17);
  pinchDistance=nextDistance;
 }else if(drag&&drag.id===e.pointerId){
  orbit-=(e.clientX-drag.x)*.006;
  pitch=THREE.MathUtils.clamp(pitch+(e.clientY-drag.y)*.002,-.05,.65);
  drag.x=e.clientX;drag.y=e.clientY;
 }
});
const releasePointer=e=>{activePointers.delete(e.pointerId);if(drag&&drag.id===e.pointerId)drag=null;if(activePointers.size<2)pinchDistance=0;};
renderer.domElement.addEventListener('pointerup',releasePointer);
renderer.domElement.addEventListener('pointercancel',releasePointer);
renderer.domElement.addEventListener('wheel',e=>{camDistance=THREE.MathUtils.clamp(camDistance+e.deltaY*.008,6,17)},{passive:true});

function formatTime(t){const m=Math.floor(t/60),s=(t%60).toFixed(2).padStart(5,'0');return String(m).padStart(2,'0')+':'+s}
function update(dt){
 // Approximate the oval's distance from its centerline to select road or runoff grip.
 const normalized=Math.sqrt((carRoot.position.x/RX)**2+(carRoot.position.z/RZ)**2);
 const distanceFromCenter=Math.abs(normalized-1)*((RX+RZ)*.5);
 const onRoad=distanceFromCenter<=ROAD*.58;
 const grip=onRoad?1:DRIVING.offRoadGrip/DRIVING.lateralGrip;
 const steerInput=(keys.left?1:0)-(keys.right?1:0);

 // Gas accelerates forward; brake slows the car and selects reverse after stopping.
 if(keys.gas){
  if(speed<0){speed=Math.min(0,speed+DRIVING.brakingDeceleration*dt);}
  else speed+=DRIVING.acceleration*dt;
 }else if(keys.brake){
  if(speed>0){
   const brakeStep=DRIVING.brakingDeceleration*dt;
   speed=Math.max(0,speed-brakeStep);
  }else{
   speed=Math.max(DRIVING.reverseLimit,speed-DRIVING.reverseAcceleration*dt);
  }
 }else{
  speed-=Math.min(Math.abs(speed),DRIVING.coastingDrag*dt)*Math.sign(speed);
 }
 speed-=Math.sign(speed)*speed*speed*DRIVING.aerodynamicDrag*dt;
 if(!onRoad){
  speed-=Math.sign(speed)*Math.min(Math.abs(speed),DRIVING.offRoadDrag*dt);
  speed=THREE.MathUtils.clamp(speed,-DRIVING.offRoadSpeedLimit,DRIVING.offRoadSpeedLimit);
 }
 speed=THREE.MathUtils.clamp(speed,DRIVING.reverseLimit,DRIVING.maxSpeed);

 // Steering response falls with speed; lateral motion is damped by tyre grip.
 const speedRatio=THREE.MathUtils.clamp(Math.abs(speed)/DRIVING.maxSpeed,0,1);
 const steeringRate=THREE.MathUtils.lerp(DRIVING.steeringAtLowSpeed,DRIVING.steeringAtMaxSpeed,speedRatio);
 if(Math.abs(speed)>.6)yaw+=steerInput*dt*steeringRate*(speed>=0?1:-1)*grip;
 lateralSpeed+=steerInput*speed*0.16*dt;
 lateralSpeed*=Math.exp(-(onRoad?DRIVING.lateralGrip:DRIVING.offRoadGrip)*dt);
 const forward=new THREE.Vector3(Math.sin(yaw),0,Math.cos(yaw));
 const right=new THREE.Vector3(forward.z,0,-forward.x);
 carRoot.position.addScaledVector(forward,speed*dt);
 carRoot.position.addScaledVector(right,lateralSpeed*dt);
 carRoot.rotation.y=yaw;

 const rx=carRoot.position.x,rz=carRoot.position.z;
 const approx=Math.atan2(rz/RZ,rx/RX);
 let angleDelta=approx-lastAngle;
 if(angleDelta>Math.PI)angleDelta-=Math.PI*2;
 if(angleDelta<-Math.PI)angleDelta+=Math.PI*2;
 if(Math.abs(speed)>1)lapProgress+=angleDelta;
 lastAngle=approx;
 const completedLaps=Math.floor(Math.max(0,lapProgress)/(Math.PI*2));
 lap=Math.min(3,completedLaps+1);
 if(completedLaps>=3&&!finished){speed=0;lateralSpeed=0;running=false;raceStarted=false;finished=true;playerFinishedAt=elapsed;playerFinishPosition=++finishOrder;const finalStandings=getStandings();const playerPlace=finalStandings.findIndex(entry=>entry.id==='player')+1;document.querySelector('#message').textContent='YARIŞ TAMAMLANDI';document.querySelector('#result-time').textContent=formatTime(elapsed);document.querySelector('#result-position').textContent=playerPlace+'. SIRA';document.querySelector('#result-detail').textContent=playerPlace===1?'MÜKEMMEL YARIŞ!':playerPlace===2?'PODYUMDA!':playerPlace===3?'PODYUMDA!':'YARIŞI TAMAMLADIN';renderFinalStandings(finalStandings);finishScreen.classList.remove('hidden')}
 else if(completedLaps>0){document.querySelector('#message').textContent='TUR '+lap}
 if(!onRoad)document.querySelector('#message').textContent='PIST SINIRI';
 else if(document.querySelector('#message').textContent==='PIST SINIRI')document.querySelector('#message').textContent=lap>1?'TUR '+lap:'BAŞLA!';
 carRoot.position.y=.04;
}
function getStandings(){
 const entries=[{id:'player',progress:lapProgress,finished:finished,finishedAt:playerFinishedAt,finishPosition:playerFinishPosition},...rivals.map((rival,index)=>({id:'rival-'+index,progress:rival.progress,finished:rival.finishedAt!==null,finishedAt:rival.finishedAt,finishPosition:rival.finishPosition}))];
 return entries.sort((a,b)=>{
  if(a.finished&&b.finished)return a.finishPosition-b.finishPosition;
  if(a.finished!==b.finished)return a.finished?-1:1;
  return b.progress-a.progress;
 });
}

function renderFinalStandings(standings){
 const list=document.querySelector('#final-standings');list.replaceChildren();
 const names={'player':'SEN','rival-0':'NOVA','rival-1':'VORTEX','rival-2':'APEX'};
 standings.forEach((entry,index)=>{const row=document.createElement('li');const place=document.createElement('b');place.textContent=String(index+1);const name=document.createElement('span');name.textContent=names[entry.id]||'RAKİP';const time=document.createElement('small');time.textContent=entry.finished&&entry.finishedAt!==null?formatTime(entry.finishedAt):'FİNİŞ YOK';row.append(place,name,time);if(entry.id==='player')row.classList.add('you');list.append(row);});
}
function updateLeaderboard(){
 const standings=getStandings();
 const playerIndex=standings.findIndex(entry=>entry.id==='player');
 document.querySelector('#position').textContent='SIRA '+(playerIndex+1)+' / 4';
 standings.forEach((entry,index)=>{const row=document.querySelector(entry.id==='player'?'#rank-player':'#rank-'+entry.id);if(row){row.querySelector('b').textContent=String(index+1);row.classList.toggle('player',entry.id==='player');row.classList.toggle('finished',entry.finished)}});
}
function animate(now){
 requestAnimationFrame(animate);const dt=Math.min((now-last)/1000,.04);last=now;
 if(running&&raceStarted&&!finished){update(dt);if(running&&raceStarted&&!finished){elapsed+=dt;updateRivals(dt)}}
 if(debugStats&&now-lastStatsUpdate>250){lastStatsUpdate=now;debugStats.textContent=`Çizim: ${renderer.info.render.calls} | Üçgen: ${renderer.info.render.triangles.toLocaleString('tr-TR')}`;}
 const speedKmh=Math.round(Math.abs(speed)*3.6);
 const gear=speedKmh<2?'N':speedKmh<35?'1':speedKmh<70?'2':speedKmh<110?'3':speedKmh<155?'4':speedKmh<195?'5':'6';
 document.querySelector('#gear').textContent=gear;
 document.querySelector('#speed').textContent=String(speedKmh).padStart(3,'0');
 document.querySelector('#lap').textContent='TUR '+lap+' / 3';
 document.querySelector('#timer').textContent=formatTime(elapsed);
 updateLeaderboard();
 const target=carRoot.position.clone().add(new THREE.Vector3(0,1.15,0));
 const behind=new THREE.Vector3(-Math.sin(yaw+orbit),0,-Math.cos(yaw+orbit));
 const camPos=target.clone().addScaledVector(behind,camDistance);
 camPos.y+=3.2+pitch*7;
 camera.position.lerp(camPos,1-Math.exp(-5*dt));camera.lookAt(target);
 renderer.render(scene,camera);
}
requestAnimationFrame(animate);
startRace();
addEventListener('resize',()=>{camera.aspect=innerWidth/innerHeight;camera.updateProjectionMatrix();renderer.setSize(innerWidth,innerHeight);renderer.setPixelRatio(Math.min(devicePixelRatio,1.25))});
document.querySelector('#loading').style.opacity='0';setTimeout(()=>document.querySelector('#loading')?.remove(),450);
