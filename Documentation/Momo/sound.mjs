import fs from 'node:fs';
import {fileURLToPath} from 'node:url';
process.chdir(fileURLToPath(new URL('.',import.meta.url)));
const rate=24000;
const rms=a=>Math.sqrt(a.reduce((s,x)=>s+x*x,0)/a.length);
const peak=a=>a.reduce((s,x)=>Math.max(s,Math.abs(x)),0);
const db=x=>(20*Math.log10(x)).toFixed(2);
function render(name,duration,score,target){
  const a=new Float64Array(Math.round(duration*rate));
  for(const [at,start,end,life,level] of score){
    let phase=0;
    for(let i=Math.round(at*rate),j=0;i<a.length;i++,j++){
      const t=j/rate;
      const hz=end+(start-end)*Math.exp(-t/(life*.48));
      phase+=Math.PI*2*hz/rate;
      const env=(1-Math.exp(-t/.008))*Math.exp(-t/life);
      a[i]+=level*env*(Math.sin(phase)+.16*Math.sin(phase*2)+.04*Math.sin(phase*3));
    }
  }
  let energy=0;
  for(let i=0;i<a.length;i++){
    const v=a[i]+.095*(a[i-1229]||0)+.056*(a[i-1999]||0);
    energy+=(v*v-energy)/(v*v>energy?110:1700);
    a[i]=v/Math.sqrt(1+energy*4)*Math.min(1,(a.length-1-i)/960);
  }
  const gain=Math.min(.74/peak(a),10**(target/20)/rms(a));
  const result=a.map(x=>Math.round(x*gain*32767)/32767);
  save(name,result);
  return result;
}
function save(name,a){
  if(peak(a)>.741||!rms(a)||a[0]||a.at(-1))throw Error(name);
  const b=Buffer.alloc(44+a.length*2);
  b.write('RIFF');b.writeUInt32LE(b.length-8,4);b.write('WAVEfmt ',8);
  b.writeUInt32LE(16,16);b.writeUInt16LE(1,20);b.writeUInt16LE(1,22);
  b.writeUInt32LE(rate,24);b.writeUInt32LE(rate*2,28);b.writeUInt16LE(2,32);
  b.writeUInt16LE(16,34);b.write('data',36);b.writeUInt32LE(b.length-44,40);
  a.forEach((v,i)=>b.writeInt16LE(Math.round(v*32767),44+2*i));
  fs.writeFileSync(name+'.wav',b);
  console.log(name,a.length/rate,db(peak(a)),db(rms(a)));
}
const drop=render('MomoDrop',.365,[[0,237,474,.056,.94],[.037,570,370,.054,.21],[.123,610,808,.070,.41],[.155,792,770,.065,.13]],-19);
const join=render('MomoJoin',.92,[[0,243,392,.087,.83],[.115,466,587,.103,.75],[.268,632,784,.116,.61],[.469,810,990,.12,.43],[.47,368,392,.147,.74],[.51,580,588,.12,.29]],-17.5);
const demo=new Float64Array(rate*5);
demo.set(join);
for(const at of [1.35,2.4,3.45,4.5])demo.set(drop,Math.round(at*rate));
save('Audition',demo);
