import {master,report} from './master.mjs';
import fs from 'node:fs';
import {fileURLToPath} from 'node:url';
process.chdir(fileURLToPath(new URL('.',import.meta.url)));
const rate=24000, tau=Math.PI*2, {sin,exp,min,abs}=Math;
const path='../../AquaHaven/Assets/AquaHaven/Content/Audio/';
const header=fs.readFileSync(path+'ChomperWarning.wav').subarray(0,44);
const peak=a=>a.reduce((p,x)=>Math.max(p,abs(x)),0);
const rms=a=>Math.sqrt(a.reduce((s,x)=>s+x*x,0)/a.length);
const db=x=>(20*Math.log10(x)).toFixed(1);
function measure(file){
  const b=fs.readFileSync(file);
  if(b.readUInt16LE(20)!==1||b.readUInt16LE(22)!==1||b.readUInt32LE(24)!==rate||
     b.readUInt16LE(34)!==16||b.toString('ascii',36,40)!=='data'||b.readUInt32LE(40)!==b.length-44)throw Error(file);
  const a=Float64Array.from(new Int16Array(b.buffer,b.byteOffset+44,(b.length-44)/2),x=>x/32768);
  let lo=0,hi=0;
  const band=a.map(x=>{lo+=.1*(x-lo); hi+=.59*(x-hi); return hi-lo});
  if(peak(a)>=.999||!rms(a))throw Error(file);
  console.log(file.split('/').pop(),a.length/rate,db(peak(a)),db(rms(a)),db(rms(band)));
}
for(const name of ['ChomperWarning','PearlCollect','EncounterClear','StarvationWarning','FishLost'])measure(path+name+'.wav');
let samples;
function note(at,midi,volume,life,bend=0,kind='bell'){
  const hz=440*2**((midi-69)/12);
  const swell=kind==='swell', drum=kind==='drum';
  const attack=swell ? .13 : drum ? .008 : .005;
  for(let i=Math.round(at*rate),j=0;i<samples.length;i++,j++){
    const t=j/rate;
    const phase=tau*hz*(t+bend*.08*(1-exp(-t/.08)))+.045*sin(tau*5*t);
    const color=drum?.49*sin(2*phase)+.27*sin(3*phase)+.065*sin(5*phase):
      swell?.25*sin(2*phase)+.12*sin(3*phase):.27*sin(2.003*phase)+.095*sin(3.98*phase)*exp(-18*t);
    samples[i]+=volume*(1-exp(-t/attack))*exp(-t/life)*(sin(phase)+color);
  }
}
function render(name,length,score){
  samples=new Float64Array(length*rate);
  score.forEach(row=>note(...row));
  // Short, filtered reflections leave the initial attack clear.
  let echo=0;
  samples.forEach((v,i)=>{
    echo+=.25*((samples[i-2039]||0)+(samples[i-3331]||0)*.62-echo);
    samples[i]=(v+.16*echo)*min(1,(samples.length-i-1)/3600);
  });
  const a=master(samples,name.startsWith('Strong'));
  const b=Buffer.alloc(44+2*a.length);
  header.copy(b); b.writeUInt32LE(b.length-8,4); b.writeUInt32LE(b.length-44,40);
  a.forEach((x,i)=>b.writeInt16LE(Math.round(x*32767),44+i*2));
  fs.writeFileSync(name+'.wav',b);
  measure(name+'.wav');
  report('Original/'+name+'.wav');
  report(name+'.wav');
}
const hinge=[[0,59,.55,.038,.65,'drum'],[.075,67,.4,.055,-.48]];
render('DailyShell-A',1.5,[...hinge,[.17,74,.68,.22,-.13],[.29,78,.58,.21],[.44,85,.48,.32],[.445,69,.65,.36],[.6,90,.16,.17]]);
render('DailyShell-B',1.5,[...hinge,[.15,64,.78,.28,-.45],[.22,71,.55,.29,-.34],[.5,83,.52,.29],[.51,76,.6,.35],[.75,80,.24,.21]]);
render('NewAquarium-A',3,[[50,57,64],[55,62,69]].flatMap((chord,k)=>chord.map((n,i)=>[k*1.14+.025*i,n,.54,.69,0,'swell'])).concat(
  [[0,69,.48,.36,-.18],[.32,76,.4,.4],[.81,78,.46,.39],[1.23,83,.44,.53],[1.85,81,.28,.46],[2.12,86,.18,.27]]));
render('NewAquarium-B',3,[[0,60,.72,.52,-.26],[.18,67,.54,.47],[.35,74,.48,.44],[.53,79,.35,.37],[.9,76,.55,.39],
  [1.32,57,.7,.84,0,'swell'],[1.38,64,.61,.8,0,'swell'],[1.42,71,.46,.75,0,'swell'],[1.45,81,.49,.59],[2,88,.19,.32]]);
render('StrongEnemy-A',1.5,[[0,52,.93,.15,.6,'drum'],[.19,52,.82,.16,.47,'drum'],[.48,46,1,.37,.45,'drum'],
  [.025,76,.34,.17,.12],[.5,70,.49,.31,.16],[.52,58,.65,.36,.15,'swell']]);
render('StrongEnemy-B',1.5,[[0,62,.74,.35,-.24,'drum'],[.05,69,.46,.24,-.26,'swell'],[.38,63,.68,.19,.16,'drum'],
  [.58,57,.83,.26,.25,'drum'],[.83,50,1,.26,.38,'drum'],[.84,74,.31,.24,.2]]);
