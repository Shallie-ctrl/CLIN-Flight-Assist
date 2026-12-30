// Validate every display triangle with the actual browser decoder and software fallback.
// Run from project root with node tools/Fleet/check.cjs
const fs=require('node:fs'),zlib=require('node:zlib'),crypto=require('node:crypto'),assert=require('node:assert/strict');
const root='src/Displays/Fleet/', source=fs.readFileSync('src/Displays/Panel.html','utf8');
const ships=JSON.parse(fs.readFileSync(root+'Ships.json')), hashes=JSON.parse(fs.readFileSync(root+'Checksums.json'));
const script=source.slice(source.indexOf('const library43='),source.indexOf('// Flight Deck: displays'));
const api=Function('document','cfg',script.replace('/*Ships43*/[]',JSON.stringify(ships))+'; return library43')(
 {createElement:()=>({getContext:()=>null}),body:{classList:{contains:()=>false}}},{theme:'classic'});
let total=0,pixelMin=Infinity;const lib=new Map();
for(const [id,[key,sha]] of Object.entries(hashes)){
 const index=Number(id),part=index>>5;
 if(!lib.has(part))lib.set(part,fs.readFileSync(root+'Hulls'+part+'.pack'));
 const buf=lib.get(part),offset=4*(index%32);
 const payload=buf.subarray(buf.readUInt32LE(offset),buf.readUInt32LE(offset+4));
 assert.equal(crypto.createHash('sha256').update(payload).digest('hex'),sha);
 const raw=zlib.gunzipSync(payload);
 const item=api.decode(raw.buffer.slice(raw.byteOffset,raw.byteOffset+raw.length));
 const assigned=ships.filter(x=>x[3]===index);
 assert.ok(assigned.length);
 for(const ship of assigned){
  assert.equal(item.tri.length,ship[9]*3);
  assert.equal(api.lookup({model:ship[0],fleetModel:index})?.[3],index);
 }
 let pixels=0;
 const ctx={canvas:{width:160,height:160},clearRect(){},createImageData(w,h){return {data:new Uint8ClampedArray(w*h*4)}},putImageData(image){
   for(let j=3;j<image.data.length;j+=4)if(image.data[j])pixels++
 }};
 api.render(ctx,item,[.4,1.15,0]);
 assert.ok(pixels>40,assigned[0][0]);
 pixelMin=Math.min(pixelMin,pixels);total+=item.tri.length/3
}
assert.equal(ships.length,254);assert.equal(Object.keys(hashes).length,253);
console.log('PASS 254 entries, 253 meshes rendered, '+total+' triangles, minimum coverage '+pixelMin+' pixels at 160x160');
