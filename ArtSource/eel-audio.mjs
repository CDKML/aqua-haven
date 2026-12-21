// Original two-note wooden chimes for #177. Run node ArtSource/eel-audio.mjs.
import {writeFileSync} from 'node:fs';
const dir = new URL('../AquaHaven/Assets/AquaHaven/Content/Audio/',import.meta.url);
const rate = 24000, gap = 3600, tail = 5280, tau = 2*Math.PI;
const A5 = 880, E5 = 659.255;
function render(name,notes) {
    const samples = new Float64Array(gap+tail);
    for(const [index,note] of notes.entries()) {
        for(let i=0;i<tail;i++) {
            const t=i/rate;
            // Rounded mallet attack, damped bar modes and a low hollow resonance.
            const p=tau*(note*t+.05*(1-Math.exp(-t/.006)));
            const tone=Math.sin(p)*Math.exp(-t/.065)
                +.27*Math.sin(p*.5)*Math.exp(-t/.086)
                +.24*Math.sin(p*3.94)*Math.exp(-t/.016)
                +.10*Math.sin(p*2.02)*Math.exp(-t/.038);
            const envelope=(1-Math.exp(-t/.0025))*Math.min(1,(tail-1-i)/720);
            const at=index*gap+i;
            for(const [delay,gain] of [[0,1],[643,.12],[1177,.065]]) {
                if(i+delay<tail) samples[at+delay]+=tone*envelope*gain*Math.min(1,(tail-1-i-delay)/480)*(index===0 ? .85 : 1);
            }
        }
    }
    const peak=samples.reduce((m,x)=>Math.max(m,Math.abs(x)),0);
    const wav=Buffer.alloc(44+2*samples.length);
    wav.write('RIFF'); wav.write('WAVEfmt ',8); wav.write('data',36);
    for(const [p,v] of [[4,wav.length-8],[16,16],[24,rate],[28,rate*2],[40,wav.length-44]]) wav.writeUInt32LE(v,p);
    for(const [p,v] of [[20,1],[22,1],[32,2],[34,16]]) wav.writeUInt16LE(v,p);
    samples.forEach((v,i)=>{
        const fade=Math.min(1,(samples.length-1-i)/480);
        wav.writeInt16LE(Math.round(16422*v*fade/peak),44+i*2);
    });
    writeFileSync(new URL(name+'.wav',dir),wav);
}
render('EelshadeCoil',[A5,E5]);
render('EelshadeRelease',[E5,A5]);
