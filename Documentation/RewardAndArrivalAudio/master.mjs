import fs from 'node:fs';
const r=24000;
const power=a=>a.reduce((s,x)=>s+x*x,0)/a.length;
const db=x=>10*Math.log10(x);
const gain=d=>10**(d/20);
function filter(a,f,q,shelf){
  const k=Math.tan(Math.PI*f/r), h=shelf?gain(3.99984):1, m=h**.4996668;
  const d=1+k/q+k*k;
  const [b,c,e]=shelf?[h+m*k/q+k*k,2*(k*k-h),h-m*k/q+k*k]:[1,-2,1];
  let u=0,v=0;
  return a.map(x=>{
    const y=b/d*x+u;
    u=(c*x-2*(k*k-1)*y)/d+v;
    v=(e*x-(1-k/q+k*k)*y)/d;
    return y;
  });
}
// BS.1770 K weighting and overlapping 400 ms windows at 24 kHz.
function loud(a){
  const y=filter(filter(a,1681.97445,.707175,true),38.13547,.500327,false);
  const blocks=[];
  for(let i=0;i+9600<=y.length;i+=2400)blocks.push(power(y.subarray(i,i+9600)));
  const mean=v=>v.reduce((s,x)=>s+x,0)/v.length;
  const active=blocks.filter(p=>db(p)-.691>=-70);
  const gate=mean(active)/10;
  return db(mean(active.filter(p=>p>=gate)))-.691;
}
function limit(a){
  // Anticipate peaks by 4 ms and recover over 65 ms without waveshaping.
  const ceiling=gain(-2.2);
  let g=1;
  return a.map((x,i)=>{
    g+=(1-g)/1560;
    for(let j=0;j<=96 && i+j<a.length;j++){
      const target=ceiling/Math.abs(a[i+j]);
      if(target<1)g=Math.min(g,target+(1-target)*j/96);
    }
    return x*g;
  });
}
export function master(a,enemy){
  const clean=filter(a,85,.707,false);
  let env=0;
  const leveled=clean.map(x=>{
    env+=(x*x-env)/(x*x>env?240:2900);
    return x*gain(-.32*Math.max(0,db(env)+16));
  });
  const target=enemy?-13.5:-14.5;
  let amount=target-loud(leveled),out;
  for(let i=0;i<4;i++){
    out=limit(leveled.map(x=>x*gain(amount)));
    amount+=target-loud(out);
  }
  return out;
}
export function report(file){
  const b=fs.readFileSync(file);
  const a=Float64Array.from(new Int16Array(b.buffer,b.byteOffset+44,(b.length-44)/2),x=>x/32768);
  console.log(file,loud(a).toFixed(2),db(power(a)).toFixed(2),db(a.reduce((p,x)=>Math.max(p,x*x),0)).toFixed(2));
}
