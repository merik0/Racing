import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { RGBELoader } from 'three/addons/loaders/RGBELoader.js';

const scene = new THREE.Scene();
scene.background = new THREE.Color(0x9bb8ce);
scene.fog = new THREE.Fog(0x9bb8ce, 115, 360);
const camera = new THREE.PerspectiveCamera(62, innerWidth / innerHeight, 0.1, 650);
const renderer = new THREE.WebGLRenderer({antialias:true, powerPreference:'high-performance'});
renderer.setPixelRatio(Math.min(devicePixelRatio, 1.65));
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
new RGBELoader().load('https://dl.polyhaven.org/file/ph-assets/HDRIs/hdr/1k/studio_small_09_1k.hdr', hdr => {
  const env = pmrem.fromEquirectangular(hdr).texture;
  scene.environment = env;
  scene.environmentIntensity = 0.85;
  hdr.dispose();
  pmrem.dispose();
}, undefined, () => pmrem.dispose());

const mat=(color,roughness=.85)=>new THREE.MeshStandardMaterial({color,roughness});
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
const asphaltBase=texLoader.load('https://raw.githubusercontent.com/pocketagent98-ai/realistic-racing-pack/main/assets/pbr_materials/asphalt_01/asphalt_01_Diffuse.png');
asphaltBase.colorSpace=THREE.SRGBColorSpace;asphaltBase.wrapS=THREE.RepeatWrapping;asphaltBase.wrapT=THREE.RepeatWrapping;asphaltBase.repeat.set(1,1);
const asphaltNormal=texLoader.load('https://raw.githubusercontent.com/pocketagent98-ai/realistic-racing-pack/main/assets/pbr_materials/asphalt_01/asphalt_01_Normal.png');asphaltNormal.wrapS=THREE.RepeatWrapping;asphaltNormal.wrapT=THREE.RepeatWrapping;
const asphaltRough=texLoader.load('https://raw.githubusercontent.com/pocketagent98-ai/realistic-racing-pack/main/assets/pbr_materials/asphalt_01/asphalt_01_Roughness.png');asphaltRough.wrapS=THREE.RepeatWrapping;asphaltRough.wrapT=THREE.RepeatWrapping;
const asphaltAO=texLoader.load('https://raw.githubusercontent.com/pocketagent98-ai/realistic-racing-pack/main/assets/pbr_materials/asphalt_01/asphalt_01_AO.png');
asphaltAO.wrapS=THREE.RepeatWrapping;asphaltAO.wrapT=THREE.RepeatWrapping;
asphaltAO.repeat.set(1,1);asphaltBase.repeat.set(1,1);asphaltNormal.repeat.set(1,1);asphaltRough.repeat.set(1,1);
roadMesh.geometry.setAttribute('uv2', roadMesh.geometry.getAttribute('uv'));
asphalt.map=asphaltBase;asphalt.normalMap=asphaltNormal;asphalt.roughnessMap=asphaltRough;asphalt.aoMap=asphaltAO;
asphalt.normalScale.set(.5,.5);asphalt.aoMapIntensity=.55;asphalt.needsUpdate=true;roadMesh.material=asphalt;
// Repeated red/white kerbs and dashed lane markers.
for(let i=0;i<SEG;i+=2){const a=i/SEG*Math.PI*2;const p=ovalPoint(a,0);const next=ovalPoint(a+.006,0);const tangent=next.clone().sub(p).normalize();const dash=new THREE.Mesh(new THREE.BoxGeometry(2.3,.045,.16),mat(0xd7d7c8));dash.position.copy(p);dash.position.y=.045;dash.rotation.y=-Math.atan2(tangent.z,tangent.x);scene.add(dash)}
// Guardrails around the outside, with regularly spaced supports.
for(let i=0;i<SEG;i++){const a=i/SEG*Math.PI*2,p=ovalPoint(a,ROAD/2+3.1);const q=ovalPoint(a+.025,ROAD/2+3.1);const d=q.distanceTo(p);const post=new THREE.Mesh(new THREE.BoxGeometry(.28,1.35,.28),rail);post.position.copy(p);post.position.y=.7;post.castShadow=true;scene.add(post);if(i%2===0){const beam=new THREE.Mesh(new THREE.BoxGeometry(d*1.25,.28,.2),rail);beam.position.copy(p).add(new THREE.Vector3(0,1.1,0));beam.rotation.y=-Math.atan2(q.z-p.z,q.x-p.x);scene.add(beam)}}
// Forest scenery is loaded from the external Kenney racing asset pack.
for(let i=0;i<18;i++){const a=i/18*Math.PI*2;const p=ovalPoint(a,ROAD/2+9);const pole=new THREE.Mesh(new THREE.CylinderGeometry(.08,.13,7,8),rail);pole.position.set(p.x,3.5,p.z);scene.add(pole);const arm=new THREE.Mesh(new THREE.BoxGeometry(1.3,.1,.12),rail);arm.position.set(p.x,6.9,p.z);scene.add(arm);const lamp=new THREE.Mesh(new THREE.BoxGeometry(.6,.15,.5),mat(0xffe2a0,.35));lamp.position.set(p.x,6.8,p.z);scene.add(lamp)}
// Start gantry.
const gateMat=mat(0xe5e8ea,.45),red=mat(0xd92f2b,.45);
for(const x of [-9,9]){const post=new THREE.Mesh(new THREE.BoxGeometry(.65,5,.65),gateMat);post.position.set(RX+x,2.5,0);post.castShadow=true;scene.add(post)}
const beam=new THREE.Mesh(new THREE.BoxGeometry(19,.65,.8),red);beam.position.set(RX,5,0);scene.add(beam);
const sign=new THREE.Mesh(new THREE.BoxGeometry(7,1.1,.2),mat(0x111923));sign.position.set(RX,5.8,0);scene.add(sign);


/* Circuit upgrade: striped kerbs, grandstands and pit complex. */
const kerbRed=mat(0xd52b2b,.72),kerbWhite=mat(0xf0f0eb,.72);
for(let i=0;i<SEG;i+=3){
  const a=i/SEG*Math.PI*2,p=ovalPoint(a,0),q=ovalPoint(a+.006,0);
  const tangent=q.clone().sub(p).normalize();
  const angle=-Math.atan2(tangent.z,tangent.x);
  for(const side of [-1,1]){
    const k=ovalPoint(a,side*(ROAD/2-.48));
    const block=new THREE.Mesh(new THREE.BoxGeometry(2.15,.16,.92),Math.floor(i/3)%2===0?kerbRed:kerbWhite);
    block.position.set(k.x,.11,k.z);block.rotation.y=angle;block.receiveShadow=true;scene.add(block);
  }
}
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
for(let i=0;i<28;i++){
  const a=i/28*Math.PI*2;
  const p=ovalPoint(a,ROAD/2+14.2);
  const q=ovalPoint(a+.008,ROAD/2+14.2);
  const tangent=q.clone().sub(p).normalize();
  const panel=new THREE.Group();
  panel.position.set(p.x,1.35,p.z);
  panel.rotation.y=-Math.atan2(tangent.z,tangent.x);
  const face=new THREE.Mesh(new THREE.BoxGeometry(6.2,1.25,.18),i%3===0?boardRed:(i%3===1?boardWhite:boardDark));
  face.castShadow=true;panel.add(face);
  const stripe=new THREE.Mesh(new THREE.BoxGeometry(6.2,.12,.2),i%2?boardRed:boardWhite);
  stripe.position.y=-.48;panel.add(stripe);
  const legMat=rail;
  for(const x of [-2.65,2.65]){
    const leg=new THREE.Mesh(new THREE.BoxGeometry(.12,1.25,.12),legMat);
    leg.position.set(x,-.95,0);panel.add(leg);
  }
  scene.add(panel);
}

// Add a visible spectator crowd to both grandstands.
const crowdMats=[mat(0xd83b35,.8),mat(0xf0c64d,.8),mat(0x2f6ca6,.8),mat(0xe9ecef,.8),mat(0x222b35,.8),mat(0x45a06a,.8)];
for(const zSide of [-1,1]){
  for(let row=0;row<6;row++){
    for(let i=0;i<48;i++){
      const x=-35+i*1.48+((row%2)*.35);
      const z=zSide*(78-4.5+row*1.05);
      const h=.32+((i*7+row*3)%5)*.045;
      const person=new THREE.Mesh(new THREE.CylinderGeometry(.11,.14,h,5),crowdMats[(i*3+row*5)%crowdMats.length]);
      person.position.set(x,2.35+row*.48+h*.5,z);
      person.castShadow=true;scene.add(person);
    }
  }
}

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
const kenneyAssetRoot='https://raw.githubusercontent.com/KenneyNL/Starter-Kit-Racing/main/models/';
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
loadKenneyScenery('decoration-forest.glb',[
 {x:-142,z:-126},{x:0,z:-158},{x:142,z:-126},
 {x:-142,z:126},{x:0,z:158},{x:142,z:126}
],42);
loadKenneyScenery('decoration-tents.glb',[
 {x:151,z:-82,rotation:Math.PI/2},{x:151,z:82,rotation:-Math.PI/2}
],24);

const modelUrl='https://raw.githubusercontent.com/JaronKBragg7337/spectral-gt-rs/main/spectral_gt_rs_game_ready.glb';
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
  acceleration: 22,
  coastingDeceleration: 5.5,
  brakingDeceleration: 34,
  maxSpeed: 58,
  reverseLimit: -4,
  steeringAtLowSpeed: 1.5,
  steeringAtMaxSpeed: 0.78
};
let speed=0,yaw=0,elapsed=0,last=performance.now(),running=false,raceStarted=false,finished=false,orbit=0,pitch=0.24,camDistance=10;
let lap=1,lastAngle=0,lapProgress=0;
const countdownEl=document.querySelector('#countdown');
const countdownNumber=document.querySelector('#countdown-number');
const finishScreen=document.querySelector('#finish-screen');
function startRace(){
 clearInterval(startRace.interval);speed=0;lap=1;elapsed=0;yaw=0;lastAngle=0;lapProgress=0;finished=false;raceStarted=false;running=false;
 Object.keys(keys).forEach(name=>keys[name]=false);
 carRoot.position.set(RX,0,0);carRoot.rotation.y=0;
 finishScreen.classList.add('hidden');countdownEl.classList.remove('hidden');
 let count=3;countdownNumber.textContent=String(count);document.querySelector('#message').textContent='HAZIR OL';
 startRace.interval=setInterval(()=>{count--;if(count>0){countdownNumber.textContent=String(count)}else{clearInterval(startRace.interval);countdownEl.classList.add('hidden');raceStarted=true;running=true;last=performance.now();document.querySelector('#message').textContent='BAŞLA!'}},850);
}
const keys={left:false,right:false,gas:false,brake:false};
const setControl=(name,value)=>{if(name in keys)keys[name]=value};
document.querySelectorAll('[data-control]').forEach(b=>{const n=b.dataset.control;b.addEventListener('pointerdown',e=>{e.preventDefault();b.setPointerCapture(e.pointerId);b.classList.add('active');setControl(n,true)});const off=()=>{b.classList.remove('active');setControl(n,false)};b.addEventListener('pointerup',off);b.addEventListener('pointercancel',off);b.addEventListener('lostpointercapture',off)});
addEventListener('keydown',e=>{if(e.code==='ArrowLeft'||e.code==='KeyA')keys.left=true;if(e.code==='ArrowRight'||e.code==='KeyD')keys.right=true;if(e.code==='ArrowUp'||e.code==='KeyW')keys.gas=true;if(e.code==='ArrowDown'||e.code==='KeyS'||e.code==='Space')keys.brake=true});
addEventListener('keyup',e=>{if(e.code==='ArrowLeft'||e.code==='KeyA')keys.left=false;if(e.code==='ArrowRight'||e.code==='KeyD')keys.right=false;if(e.code==='ArrowUp'||e.code==='KeyW')keys.gas=false;if(e.code==='ArrowDown'||e.code==='KeyS'||e.code==='Space')keys.brake=false});
document.querySelector('#pause').onclick=()=>{running=false;document.querySelector('#pause-screen').classList.remove('hidden')};
document.querySelector('#resume').onclick=()=>{if(raceStarted&&!finished)running=true;last=performance.now();document.querySelector('#pause-screen').classList.add('hidden')};
document.querySelector('#restart').onclick=()=>{document.querySelector('#pause-screen').classList.add('hidden');startRace()};
document.querySelector('#race-again').onclick=()=>startRace();
document.querySelector('#camera').onclick=()=>{orbit=0;pitch=.24;camDistance=10};
carRoot.position.set(RX,0,0);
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
 if(keys.gas)speed+=DRIVING.acceleration*dt;else speed-=DRIVING.coastingDeceleration*dt;
 if(keys.brake)speed-=DRIVING.brakingDeceleration*dt;
 speed=THREE.MathUtils.clamp(speed,DRIVING.reverseLimit,DRIVING.maxSpeed);
 const steerInput=(keys.left?1:0)-(keys.right?1:0); // Left and right controls match their directions.
 const speedRatio=THREE.MathUtils.clamp(Math.abs(speed)/DRIVING.maxSpeed,0,1);
 const steeringRate=THREE.MathUtils.lerp(DRIVING.steeringAtLowSpeed,DRIVING.steeringAtMaxSpeed,speedRatio);
 yaw+=steerInput*dt*steeringRate*(speed>=0?1:-1);
 const forward=new THREE.Vector3(Math.sin(yaw),0,Math.cos(yaw));
 carRoot.position.addScaledVector(forward,speed*dt);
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
 if(completedLaps>=3&&!finished){speed=0;running=false;raceStarted=false;finished=true;document.querySelector('#message').textContent='YARIŞ TAMAMLANDI';document.querySelector('#result-time').textContent=formatTime(elapsed);finishScreen.classList.remove('hidden')}
 else if(completedLaps>0){document.querySelector('#message').textContent='TUR '+lap}
 // Measure distance from the oval centerline and slow the car on the runoff.
 const normalized=Math.sqrt((rx/RX)**2+(rz/RZ)**2);
 const distanceFromCenter=Math.abs(normalized-1)*((RX+RZ)*.5);
 if(distanceFromCenter>ROAD*.58){speed*=Math.pow(.12,dt);document.querySelector('#message').textContent='PIST SINIRI'}
 else if(document.querySelector('#message').textContent==='PIST SINIRI'){
  document.querySelector('#message').textContent=lap>1?'TUR '+lap:'BAŞLA!';
 }
 carRoot.position.y=.04;
}
function animate(now){
 requestAnimationFrame(animate);const dt=Math.min((now-last)/1000,.04);last=now;
 if(running&&raceStarted&&!finished){update(dt);if(running&&raceStarted&&!finished)elapsed+=dt}
 const speedKmh=Math.round(Math.abs(speed)*3.6);
 const gear=speedKmh<2?'N':speedKmh<35?'1':speedKmh<70?'2':speedKmh<110?'3':speedKmh<155?'4':speedKmh<195?'5':'6';
 document.querySelector('#gear').textContent=gear;
 document.querySelector('#speed').textContent=String(speedKmh).padStart(3,'0');
 document.querySelector('#lap').textContent='TUR '+lap+' / 3';
 document.querySelector('#timer').textContent=formatTime(elapsed);
 const target=carRoot.position.clone().add(new THREE.Vector3(0,1.15,0));
 const behind=new THREE.Vector3(-Math.sin(yaw+orbit),0,-Math.cos(yaw+orbit));
 const camPos=target.clone().addScaledVector(behind,camDistance);
 camPos.y+=3.2+pitch*7;
 camera.position.lerp(camPos,1-Math.exp(-5*dt));camera.lookAt(target);
 renderer.render(scene,camera);
}
requestAnimationFrame(animate);
startRace();
addEventListener('resize',()=>{camera.aspect=innerWidth/innerHeight;camera.updateProjectionMatrix();renderer.setSize(innerWidth,innerHeight);renderer.setPixelRatio(Math.min(devicePixelRatio,1.65))});
document.querySelector('#loading').style.opacity='0';setTimeout(()=>document.querySelector('#loading')?.remove(),450);
