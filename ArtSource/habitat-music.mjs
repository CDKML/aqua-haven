// node ArtSource/habitat-music.mjs — deterministic acoustic synthesis, no samples.
import {readFileSync,writeFileSync,mkdirSync} from 'node:fs';
import assert from 'node:assert/strict';
const dir=new URL('../Documentation/HabitatMusic/',import.meta.url);
// The calm masters ship with the game; only the attack previews stay with the documentation.
const masters=new URL('../AquaHaven/Assets/AquaHaven/Content/Audio/',import.meta.url);
mkdirSync(dir,{recursive:true});
const rate=24000,N=32*rate,tau=2*Math.PI;
function original(name){
    const wav=readFileSync(new URL('../AquaHaven/Assets/AquaHaven/Content/Audio/'+name+'.wav',import.meta.url));
    assert.equal(wav.length,44+4*N);
    assert.deepEqual([20,22,34].map(i=>wav.readUInt16LE(i)),[1,2,16]);
    assert.equal(wav.readUInt32LE(24),rate);
    return Float64Array.from({length:2*N},(_,i)=>wav.readInt16LE(44+2*i)/32768);
}
const reference=original('Afterglow'), attack=original('Undertow');
const rms=a=>Math.sqrt(a.reduce((s,v)=>s+v*v,0)/a.length);
const db=x=>(20*Math.log10(x)).toFixed(2);
const target=rms(reference);
const smooth=x=>x*x*(3-2*x);
const harmony=[
    [45,52,61,71],[45,52,61,71],[42,49,57,64],[42,49,57,64],
    [38,45,54,61],[38,45,54,61],[40,47,57,66],[40,47,56,64]
];
// Attack, decay, partial frequency ratios and gains.
const colors={
    mist:[.67,2.1,[[1,1],[2.002,.16],[3,.04]]],
    reed:[.29,1.52,[[1,1],[2,.06],[3.005,.12]]],
    wood:[.009,.24,[[1,1],[2.01,.22],[3.94,.18],[.5,.32]]],
    harp:[.014,.57,[[1,1],[2,.29],[3,.12],[4.01,.04]]],
    bronze:[.046,1.21,[[1,1],[2.003,.16],[2.76,.07],[4.09,.025]]]
};
function strike(out,start,key,level,pan,color){
    const [rise,decay,modes]=colors[color];
    const hz=440*2**((key-69)/12), length=Math.ceil((rise+4*decay)*rate);
    const offset=Math.round(start*rate);
    for(let i=0;i<length;i++){
        const t=i/rate;
        const bend=color==='reed' ? .018*Math.sin(tau*3.6*t):0;
        const phase=tau*(hz*t+bend);
        const env=level*smooth(Math.min(1,t/rise))*Math.exp(-t/decay)
            *smooth(Math.min(1,(length-i)/(.12*rate)));
        let v=0;
        for(const [ratio,amp] of modes)
            v+=amp*Math.sin(phase*ratio)*Math.exp(-t*Math.max(0,ratio-1)/decay);
        const j=2*((offset+i)%N);
        out[j]+=env*v*Math.sqrt(1-pan);
        out[j+1]+=env*v*Math.sqrt(1+pan);
    }
}
const canopy=[
    [[.25,76],[1,81],[2.5,83]],[[.25,81],[1.75,76]],
    [[.25,73],[1,76],[2.5,81]],[[1,80],[2.5,76]],
    [[.25,78],[1,81],[2.5,85]],[[.25,81],[1.75,78]],
    [[.25,76],[1.75,78],[2.5,81]],[[1,80],[2.5,76]]
];
const terrace=[
    [[.8,81],[2.8,76]],[[1.8,73]],[[.8,76],[2.8,73]],[[1.8,69]],
    [[.8,78],[2.8,81]],[[1.8,85]],[[.8,83],[2.8,81]],[[.8,80],[2.8,83]]
];
function render(forest){
    const out=new Float64Array(2*N);
    harmony.forEach(([root,fifth,third,top],b)=>{
        const t=b*4;
        for(const [n,key] of [root+12,fifth+12,third+12,top].entries())
            strike(out,t+.09*n,key,[.11,.055,.048,.032][n],[-.17,.23,-.38,.35][n],forest?'mist':'reed');
        if(forest){
            for(const [dt,k] of [[0,root+12],[1.5,fifth+12],[2,third+12],[3.5,fifth+12]])
                strike(out,t+dt,k,.046,.31,'wood');
            for(const [dt,k] of canopy[b]) strike(out,t+dt,k,.097,-.19,'wood');
        }else{
            for(const [n,key] of [root,root+12,fifth+12,third+12].entries())
                strike(out,t+n*.19,key,.068,.25-n*.13,'harp');
            for(const [dt,k] of terrace[b]) strike(out,t+dt,k,.057,.12,'bronze');
        }
    });
    // Reflect each dry channel into the opposite side, wrapping tails across the loop.
    const wet=out.slice();
    for(const [delay,gain] of (forest?[[.13,.14],[.375,.12]]:[[.22,.21],[.53,.14],[.83,.08]])){
        const d=2*Math.round(delay*rate);
        for(let i=0;i<out.length;i++) wet[(i+d)%out.length]+=gain*out[i^1];
    }
    const scale=target/rms(wet);
    return wet.map(v=>v*scale);
}
function save(name,a,to){
    const peak=a.reduce((m,x)=>Math.max(m,Math.abs(x)),0);
    assert(peak<.95);
    const wav=Buffer.alloc(44+a.length*2);
    wav.write('RIFF');wav.write('WAVEfmt ',8);wav.write('data',36);
    for(const [p,v] of [[4,wav.length-8],[16,16],[24,rate],[28,rate*4],[40,wav.length-44]])wav.writeUInt32LE(v,p);
    for(const [p,v] of [[20,1],[22,2],[32,4],[34,16]])wav.writeUInt16LE(v,p);
    a.forEach((v,i)=>wav.writeInt16LE(Math.round(32767*v),44+i*2));
    writeFileSync(new URL(name+'.wav',to),wav);
    console.log(name,db(rms(a)),'RMS',db(peak),'peak');
}
console.log('Reference RMS',db(target));
for(const name of ['Canopy','Terrace']){
    const calm=render(name==='Canopy');
    save(name,calm,masters);
    save(name+'-Undertow',calm.map((v,i)=>{
        const t=Math.floor(i/2)/rate;
        const f=smooth(Math.max(0,Math.min(1,(t-4)/3,(24-t)/4)));
        return v*(1-.32*f)+attack[i]*f;
    }),dir);
}
