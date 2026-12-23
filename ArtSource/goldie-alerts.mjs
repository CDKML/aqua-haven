// Run from the repository root with node ArtSource/goldie-alerts.mjs
import fs from 'node:fs';
const rate=24000, tau=2*Math.PI, out='Documentation/GoldieAlerts/';
fs.mkdirSync(out,{recursive:true});
function read(name) {
  const b=fs.readFileSync('AquaHaven/Assets/AquaHaven/Content/Audio/'+name+'.wav');
  if(b.readUInt32LE(24)!==rate || b.readUInt16LE(34)!==16 || b.toString('ascii',36,40)!=='data') throw Error(name);
  return Float64Array.from(new Int16Array(b.buffer,b.byteOffset+44,(b.length-44)/2),x=>x/32768);
}
const peak=a=>a.reduce((p,x)=>Math.max(p,Math.abs(x)),0);
const rms=a=>Math.sqrt(a.reduce((s,x)=>s+x*x,0)/a.length);
const db=x=>(20*Math.log10(x)).toFixed(1);
function save(name,a,ch=1) {
  if(peak(a)>=1||!Number.isFinite(rms(a))) throw Error(name);
  console.log(name,db(peak(a)),db(rms(a)));
  const b=Buffer.alloc(44+2*a.length);
  b.write('RIFF');b.writeUInt32LE(b.length-8,4);b.write('WAVEfmt ',8);
  b.writeUInt32LE(16,16);b.writeUInt16LE(1,20);b.writeUInt16LE(ch,22);
  b.writeUInt32LE(rate,24);b.writeUInt32LE(rate*2*ch,28);b.writeUInt16LE(2*ch,32);
  b.writeUInt16LE(16,34);b.write('data',36);b.writeUInt32LE(b.length-44,40);
  a.forEach((v,i)=>b.writeInt16LE(Math.round(v*32767),44+2*i));
  fs.writeFileSync(out+name+'.wav',b);
}
function cue(seconds,score) {
  const a=new Float64Array(Math.round(seconds*rate));
  // A soft mallet, a hollow ringing partial and a pitch bend through the attack.
  function note(at,hz,level,decay,bend=0,bright=.22,attack=.006) {
    for(let i=Math.round(at*rate);i<a.length;i++){
      const t=i/rate-at, p=tau*hz*(t+bend*.041*(1-Math.exp(-t/.041)));
      const e=level*(1-Math.exp(-t/attack))*Math.exp(-t/decay);
      a[i]+=e*(Math.sin(p)+Math.exp(-t/.115)*(bright*Math.sin(2.006*p)+.14*Math.sin(3.018*p))+.08*Math.sin(p*1.004));
    }
  }
  score(note);
  for(const [delay,gain] of [[.073,.092],[.121,.055],[.183,.038]])
    for(let i=a.length-1;i>=rate*delay;i--) a[i]+=gain*a[i-Math.round(delay*rate)];
  const p=peak(a);
  return a.map((v,i)=>.84*Math.tanh(1.48*v/p)*Math.min(1,(a.length-i-1)/1800));
}
const warning=cue(1.11,n=>{
  for(const [t,h,g,d] of [[0,587,.95,.109],[.19,880,1,.135],[.51,784,.91,.165]]){
    n(t,h,g,d,-.24,.32); n(t+.012,h/2,.45,d,-.11);
  }
  n(.59,1175,.16,.09,-.37);
});
const lost=cue(1.26,n=>{
  for(const [t,h,g] of [[0,880,1],[.235,659,.87],[.49,554,.93],[.705,440,.72]]){
    n(t,h,g,.185,.045,.18,.009); n(t+.016,h/2,.43,.21,.03,.12,.014);
  }
  n(.71,659,.24,.21);
});
const crab=cue(1.12,n=>{
  n(0,231,1,.085,1.8,.44,.002); n(.004,553,.68,.054,.8,.42,.001);
  for(const [t,h] of [[.092,988],[.235,740],[.422,494]]){
    n(t,h,.95,.127,-.32,.19); n(t+.007,h/2,.62,.15,-.26);
    n(t+.071,h*1.52,.23,.043,-.42);
  }
  n(.56,370,.46,.156,.085);
});
const names=['StarvationWarning','FishLost','EnemyLoss'], fresh=[warning,lost,crab];
const old=names.map(read);
fresh.forEach((a,i)=>{
  if(a.length!==old[i].length)throw Error(names[i]);
  console.log('Original',names[i],db(peak(old[i])),db(rms(old[i])),'change',db(rms(a)/rms(old[i])));
  save(names[i],a);
});
const beds=[read('Afterglow'),read('Afterglow'),read('Terrace')], attack=read('Undertow');
function mix(compare){
  const count=compare?6:3, span=rate*3, a=new Float64Array(count*span*2);
  for(let k=0;k<count;k++){
    const j=compare?Math.floor(k/2):k, fx=(compare&&k%2===0?old:fresh)[j];
    for(let i=0;i<span;i++){
      const f=i-rate*.6, t=f/rate, fade=Math.min(1,i/2400,(span-i-1)/3600);
      const u=Math.max(0,Math.min(1,(t-.6)/1.2));
      const duck=j && t>=0 ? .55+.45*u*u*(3-2*u) : 1;
      for(let c=0;c<2;c++){
        const s=(rate*(9+j*4)+i)*2+c;
        const music=j===2 ? .68*beds[j][s]+attack[s] : beds[j][s];
        a[(k*span+i)*2+c]=fade*(.25*duck*music+.76*(j ? .7 : .6)*(fx[f]??0));
      }
    }
  }
  save(compare?'Current-vs-New':'With-Music',a,2);
}
mix(true);mix(false);
