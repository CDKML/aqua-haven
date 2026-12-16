// Run with node ArtSource/enemy-loss.mjs. Deterministic mono one-shot for #98.
import {writeFileSync, mkdirSync} from 'node:fs';
const dir = new URL('../Documentation/AudioAuditions/', import.meta.url);
mkdirSync(dir, {recursive:true});
const rate=24000, samples=new Float64Array(rate*1.12), tau=2*Math.PI;
let seed=98, low=0, mid=0;
const sin=Math.sin, exp=Math.exp;
for(let i=0;i<samples.length;i++){
    const t=i/rate;
    // Cushioned impact with a woody upper resonance for small speakers.
    const phase=tau*(122*t+1.6*(1-exp(-t/.023)));
    seed=(Math.imul(seed,1664525)+1013904223)>>>0;
    mid+=.36*(seed/2147483648-1-mid);
    low+=.073*(mid-low);
    samples[i]=(1-exp(-t/.004))*(exp(-t/.066)*(.62*sin(phase)+.36*sin(phase*2.03)+.14*sin(phase*3.1))
        +1.25*(mid-low)*exp(-t/.112));
}
// Each small bubble rises in pitch as it detaches. The phrase descends E–C#–A.
for(const [start,hz,gain,decay] of [[.092,659.26,.43,.075],[.235,554.37,.38,.093],[.422,440,.34,.15]]){
    for(let i=Math.round(start*rate);i<samples.length;i++){
        const t=i/rate-start;
        const phase=tau*hz*(t-.0023*(1-exp(-t/.016)));
        samples[i]+=gain*(1-exp(-t/.006))*exp(-t/decay)*
            (sin(phase)+.23*sin(phase*1.997)*exp(-t/.07)+.13*sin(phase*.5));
    }
}
for(const [delay,gain] of [[.043,.12],[.079,.07],[.129,.045]]){
    const d=Math.round(delay*rate);
    for(let i=samples.length-1;i>=d;i--) samples[i]+=gain*samples[i-d];
}
const peak=samples.reduce((m,x)=>Math.max(m,Math.abs(x)),0);
const wav=Buffer.alloc(44+2*samples.length);
wav.write('RIFF'); wav.write('WAVEfmt ',8); wav.write('data',36);
for(const [p,v] of [[4,wav.length-8],[16,16],[24,rate],[28,rate*2],[40,wav.length-44]]) wav.writeUInt32LE(v,p);
for(const [p,v] of [[20,1],[22,1],[32,2],[34,16]]) wav.writeUInt16LE(v,p);
// Soft saturation brings out the quieter bubble tails while keeping impact headroom.
samples.forEach((v,i)=>wav.writeInt16LE(Math.round(16422*Math.tanh(2.45*v/peak)/Math.tanh(2.45)*Math.min(1,(samples.length-1-i)/1920)),44+i*2));
writeFileSync(new URL('Adventure-Enemy-Loss.wav',dir),wav);
