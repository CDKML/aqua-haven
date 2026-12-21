// Original shell clacks with damped wooden resonances. No samples.
import {writeFileSync} from 'node:fs';
const rate=24000,tau=2*Math.PI;
for(const [state,pitches,delay] of [['Grip',[587.33,440],.082],['Release',[440,880],.125]]){
    const s=new Float64Array(rate*.42);
    let seed=180;
    for(const [index,f] of pitches.entries()){
        const start=Math.round(index*delay*rate);
        for(let i=start;i<s.length;i++){
            const t=(i-start)/rate;
            seed=(Math.imul(seed,1664525)+1013904223)>>>0;
            const click=(seed/2147483648-1)*Math.exp(-t/.004);
            const phase=tau*f*t;
            const decay=state==='Release' && index===1 ? .078 : .044;
            const bar=Math.sin(phase)+.29*Math.sin(2.07*phase)+.12*Math.sin(3.43*phase);
            s[i]+=(1-Math.exp(-t/.0013))*(.85*click+bar*Math.exp(-t/decay));
        }
    }
    const peak=Math.max(...s.map(Math.abs));
    const wav=Buffer.alloc(44+2*s.length);
    wav.write('RIFF');wav.write('WAVEfmt ',8);wav.write('data',36);
    for(const [p,v] of [[4,wav.length-8],[16,16],[24,rate],[28,rate*2],[40,wav.length-44]])wav.writeUInt32LE(v,p);
    for(const [p,v] of [[20,1],[22,1],[32,2],[34,16]])wav.writeUInt16LE(v,p);
    s.forEach((v,i)=>wav.writeInt16LE(Math.round(16422*v/peak*Math.min(1,(s.length-1-i)/480)),44+2*i));
    writeFileSync(new URL('../../AquaHaven/Assets/AquaHaven/Content/Audio/Reefcrab'+state+'.wav',import.meta.url),wav);
}
