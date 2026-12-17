// Original Rolling Siege pixel sprites. Run with Node 22+ from the project root.
// Coordinates face left. Frames 0–3 walk or fly, 4 braces, 5 fires.
import { writeFileSync } from 'node:fs'
import { deflateSync, crc32 } from 'node:zlib'

const ink=0x1b162e, ivory=0xfff4c7, gold=0xffb338, red=0xff4257, blue=0x73f9ff
const themes=[
  [0x315443,0x70bd38,0xc8fa64], [0x652e42,0xd55538,0xffcb63],
  [0x443359,0xa97653,0xffc24b], [0x422469,0xa75fee,0x80ffff],
  [0x304788,0x54a9ec,0xe0ffff], [0x374c77,0x99dcff,0xffffff],
  [0x772846,0xdb682c,0xffd444], [0x562449,0xc34862,0xffdf81],
  [0x224652,0x4ea765,0xcbfc51], [0x442758,0xb34198,0xff90de],
  [0x472037,0xec4430,0xffca32], [0x3d2741,0x846180,0xff6531],
  [0x304b67,0x19be9b,0xbfff92], [0x502675,0xc775ff,0xffdf9a],
  [0x493452,0xb18276,0xffedd0], [0x243455,0x347eaa,0x66ffd8],
  [0x3a3a80,0x6975ea,0xfef186], [0x3c4469,0xaccced,0xffffff],
  [0x7c263c,0xe48526,0xffea81], [0x40234c,0xbf2550,0xffcc55]
]
function draw(id,f){
  const [dark,mid,light]=themes[id], gait=[0,1,0,-1,0,0][f]
  const recoil=f===5?2:0, rise=f===4?1:gait
  const pixels=Array.from({length:32},()=>Array(32).fill(0))
  function box(x,y,w,h,c){
    for(let j=y;j<y+h;j++)for(let i=x;i<x+w;i++)
      if(i>0&&i<31&&j>0&&j<31)pixels[j][i]=c
  }
  function line(x,y,u,v,c,w=1){
    let n=Math.max(1,Math.abs(u-x),Math.abs(v-y))
    for(let i=0;i<=n;i++)box(Math.round(x+(u-x)*i/n),Math.round(y+(v-y)*i/n),w,w,c)
  }
  function oval(x,y,w,h,c){
    for(let j=-h;j<=h;j++){
      let r=Math.round(w*Math.sqrt(1-j*j/(h*h)))
      box(x-r,y+j,2*r+1,1,c)
    }
  }
  function shell(x,y,w,h){
    oval(x,y,w,h,ink);oval(x,y-1,w-1,h-1,dark)
    oval(x-1,y-2,w-2,h-2,mid);line(x-w+3,y-h+2,x-1,y-h+1,light)
  }
  function gem(x,y,w,h,c){
    for(let j=-h;j<=h;j++){
      let r=Math.round(w*(1-Math.abs(j/h)))
      box(x-r,y+j,2*r+1,1,j>0?dark:c)
      if(r>0)box(x-r,y+j,1,1,ivory)
    }
  }
  function eye(x,y,c=gold){
    box(x-1,y-1,6,5,ink);box(x,y,3,3,f===4?ivory:c);box(x,y,1,1,0xffffff)
    line(x-1,y-2,x+3,y-1,dark)
  }
  function feet(y,n=2){
    for(let i=0;i<n;i++){
      let x=9+Math.round(13*i/(n-1)),k=gait*(i%2?1:-1)
      line(x,y-6,x+2*k,y-1,ink,3);box(x-2+2*k,y-Math.max(0,k),6,3,dark)
      box(x-2+2*k,y-Math.max(0,k),4,1,light)
    }
  }
  function wing(x,y,dy){
    for(let k=0;k<4;k++){
      let u=x+11-k,v=y+dy+4*k
      line(x,y+k,u,v,dark,3);line(x,y+k,u,v,mid,2);line(u-2,v,u,v,light)
    }
  }
  function cannon(x,y){
    box(x,y-3,12,8,ink);box(x+1,y-2,11,5,dark);box(x+2,y-2,10,2,light)
    box(x+1,y-3,3,7,mid);box(x,y-1,2,3,f===4?ivory:red)
  }
  let y=17+rise
  switch(id){
    case 0: // Briar boar
      feet(25,4)
      for(let x=11;x<=23;x+=4)line(x,y-4,x+4,y-12+(x%3),light,3)
      shell(18,y,10,8);shell(10,y+1,7,6);box(3,y+1,6,4,0x8e5141)
      line(8,y+5,3,y,ivory,2);eye(7,y-2,red);break
    case 1: // Acorn slinger
      feet(25);shell(17,y+2,7,8);oval(14,y-2,9,6,0xffa54b)
      oval(15,y-6,12,6,mid);box(4,y-6,22,3,dark)
      line(16,y-11,20,y-14,0x54934a,3);box(8,y-10,6,2,ivory)
      eye(8,y-3);cannon(2+recoil,y+3);break
    case 2: // Drill mole
      feet(25,3);shell(20,y,9,9)
      for(let i=0;i<11;i++)box(2+i,y+2-(i>>1),1,1+2*(i>>1), (i+f)%4<2?0x8394b3:0xdfe9ef)
      box(12,y-4,3,13,dark);eye(15,y-3,blue)
      box(10,y-7,18,3,gold);oval(17,y-9,4,4,ink);oval(17,y-9,3,3,ivory);break
    case 3: // Geode crab
      feet(24,4);for(let i=0;i<3;i++)gem(11+6*i,y-6+(i===1?-2:1),4,7,light)
      shell(17,y+3,10,6);eye(11,y,blue);eye(18,y,blue)
      for(let x of [5,26]){oval(x,y+1,4,5,mid);box(x-1,y-4,3,4,ink)}break
    case 4: // Ice ray
      wing(16,y,-9+gait*4);line(20,y,29,y+gait*3,light,2)
      shell(13,y,10,5);eye(6,y-1,blue)
      for(let x of [9,15,21])gem(x,y+5,2,4,light);break
    case 5: // Tusk yak
      feet(25,4);shell(18,y,10,9);shell(10,y,7,7)
      for(let x=10;x<=26;x+=4)line(x,y-2,x-1,y+5+(x%3),light,2)
      line(9,y+5,3,y+2,ivory,3);line(3,y+2,2,y-4,ivory,2)
      line(13,y-4,19,y-11,gold,3);eye(6,y-2,blue);break
    case 6: // Sun scarab
      feet(24,4);shell(17,y,10,9)
      for(let x=14;x<24;x+=4)line(x,y-7,x+2,y+4,light,2)
      shell(8,y+1,5,5);line(7,y-2,3,y-8,light,2);eye(5,y,blue)
      oval(16,y-10,5,5,dark);oval(16,y-10,4,4,gold);oval(15,y-11,2,2,ivory);break
    case 7: // Dune scorpion
      feet(25,4);line(22,20,27,11,dark,4);line(28,11,22,6,mid,3)
      line(22,6,12+gait*2,6,light,3);gem(12+gait*2,8,3,5,red)
      shell(16,y+3,10,6);eye(9,y+1);oval(5,y+4,4,4,mid);box(1,y+3,5,2,ink);break
    case 8: // Bog toad
      feet(24);oval(22,y+4,6,6,dark);shell(14,y+1,11,8)
      oval(12,y+4,8,3,light);line(4,y+2,19,y+2,ink)
      for(let x of [8,17]){oval(x,y-6,5,5,mid);eye(x-2,y-7,red)}
      oval(7,y+5,f===4?6:3,3,0xf8a152);break
    case 9: // Spore jelly
      for(let x=6;x<26;x+=4)line(x,y-1,x+gait*3,y+7+x%3,x%3?mid:light,2)
      shell(16,y-2,12,9);box(5,y-1,22,3,dark);eye(9,y-3,blue)
      for(let x of [9,16,22])oval(x,y-7+x%2,2,1,light);break
    case 10: // Ember hound
      feet(25,4);line(20,y,28,y-7+gait*3,red,3)
      for(let x=9;x<25;x+=4)line(x,y,x+4,y-10+((f+x)%5),gold,3)
      shell(17,y+2,10,6);shell(9,y,6,6);box(2,y+1,8,4,dark)
      line(10,y-4,13,y-10,mid,3);eye(5,y-2,ivory);box(4,y+3,2,2,ivory);break
    case 11: // Kiln walker
      feet(25);box(17,y-13,6,11,dark);box(16,y-13,8,2,light)
      shell(17,y+1,10,9);cannon(2+recoil,y)
      for(let x of [17,20,23])box(x,y-3,2,7,light);break
    case 12: // Jade mantis
      feet(25);line(16,21,26,11,dark,5);line(17,21,26,11,mid,3)
      line(14,y,17,24,light,3);line(12,y-5,5,y-13,light);line(16,y-5,19,y-13,light)
      shell(13,y-4,7,5);eye(8,y-5,red)
      for(let x of [4,18]){line(x+7,22,x,y-1,mid,2);line(x,y-1,x-2,y+5+gait,ivory,2)}break
    case 13: // Prism moth
      for(let k of [-1,1]){
        oval(21,y+k*(6+gait),7,6,dark);oval(21,y+k*(6+gait),6,5,mid)
        gem(21,y+k*(6+gait),3,4,light)
      }
      shell(12,y,8,5);line(10,y-2,3,y-9,mid,2);eye(6,y-1,blue);break
    case 14: // Bone arbalist
      feet(25);shell(17,y+3,7,7);oval(15,y-4,8,7,light)
      eye(9,y-5,red);eye(16,y-5,red);for(let x of [11,14,17])box(x,y,2,3,ink)
      line(4,y+3,8,y-5,dark,2);line(4,y+3,8,y+10,dark,2)
      line(1,y+3,19,y+3,ivory,2);gem(3,y+3,2,2,red);break
    case 15: // Lantern wisp
      for(let x=10;x<=24;x+=4)line(x,y,x+gait*3,y+7+x%5,mid,3)
      shell(17,y-2,10,9);oval(15,y-1,7,5,ink);eye(10,y-3,light);eye(17,y-3,light)
      line(10,y,5,y-3,gold);box(2,y-2,6,8,dark);box(3,y-1,4,5,light);break
    case 16: // Storm rook
      wing(15,y,-10+gait*4);shell(13,y,8,6);line(18,y,28,y+4,dark,3)
      line(2,y+2,9,y-1,light,3);eye(8,y-3,ivory)
      line(13,y-3,19,y-10,light,2);line(13,y+4,9,y+8,gold,2);break
    case 17: // Gale skiff
      for(let x of [9,22]){
        line(x,y-9,x,y,dark,2);line(x-6+Math.abs(gait)*4,y-9,x+6-Math.abs(gait)*4,y-9,light,2)
      }
      shell(16,y,11,6);oval(12,y-2,5,3,0x36b8ed);box(9,y-4,4,2,ivory)
      cannon(4+recoil,y+4);box(26,y-1,3,4,gold);break
    case 18: // Lion lancer
      feet(25);shell(20,y+2,8,6);oval(11,y-1,9,9,dark)
      for(let k=0;k<8;k++)gem(11+Math.round(8*Math.cos(k*.785)),y-1+Math.round(8*Math.sin(k*.785)),3,4,mid)
      oval(11,y-1,6,6,light);eye(6,y-3,red);box(5,y+1,5,2,ink)
      line(2,y+5,24,y+5,gold,2);gem(4,y+5,3,2,ivory);break
    case 19: // Crown battery
      feet(25,3);shell(18,y,10,9)
      for(let x of [10,16,22])gem(x,y-9,3,5,light)
      box(9,y-7,17,3,gold);eye(14,y-2,red)
      cannon(2+recoil,y-1);cannon(5+recoil,y+5);break
  }
  if(f===4 || f===5){
    const x=f===4?5:3
    line(x-2,16,x+2,16,gold)
    line(x,13,x,19,gold)
    box(x-1,15,3,3,ivory)
  }
  // Outline every exposed pixel so pale creatures survive snow and dark ones survive lava.
  const result=pixels.map(row=>row.slice())
  for(let j=1;j<31;j++)for(let i=1;i<31;i++)if(pixels[j][i])
    for(let [x,v] of [[i-1,j],[i+1,j],[i,j+1],[i,j-1]])result[v][x] ||= ink
  return result
}
function u32(n){ const b=Buffer.alloc(4);b.writeUInt32BE(n);return b }
function chunk(name,bytes){
  const data=Buffer.concat([Buffer.from(name),bytes])
  return Buffer.concat([u32(bytes.length),data,u32(crc32(data))])
}
function png(path,w,h,pixel){
  const rows=Buffer.alloc((w*4+1)*h)
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
    const c=pixel(x,y)
    if(c)rows.writeUInt32BE(c*256+255,(w*4+1)*y+1+x*4)
  }
  writeFileSync(path,Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),
    chunk('IHDR',Buffer.concat([u32(w),u32(h),Buffer.from([8,6,0,0,0])])),
    chunk('IDAT',deflateSync(rows)),chunk('IEND',Buffer.alloc(0))]))
}
const sprites=themes.map((_,i)=>Array.from({length:6},(_,f)=>draw(i,f)))
png('Assets/RollingSiege/Resources/WorldEnemies.png',192,640,
    (x,y)=>sprites[y>>5][x>>5][y%32][x%32])
png('Documentation/WorldEnemies.png',384,480,(x,y)=>{
  const col=Math.floor(x/96), row=Math.floor(y/96)
  const id=row*4+col
  return sprites[id][0][Math.floor(y%96/3)][Math.floor(x%96/3)] || ((id>>1)%2?0x35435d:0x26314a)
})
