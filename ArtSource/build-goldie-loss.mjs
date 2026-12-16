import {readFileSync,writeFileSync} from 'node:fs';
import './enemy-loss.mjs';
const root=new URL('../',import.meta.url),content='AquaHaven/Assets/AquaHaven/Content/';
let html=readFileSync(new URL('goldie-loss.html',import.meta.url),'utf8');
for(const [id,path] of Object.entries({
  HUD:'Documentation/Screenshots/AdventureStarveRescuePhone.png',
  lost:content+'Audio/FishLost.wav',
  hit:'Documentation/AudioAuditions/Adventure-Enemy-Loss.wav',
  ...Object.fromEntries(['Goldie0','Goldie1','Fan','Wing','SunlitCove'].map(id=>[id,content+'Art/'+id+'.png']))
})){
  const mime=path.endsWith('.wav')?'audio/wav':'image/png';
  html=html.replace('@'+id+'@','data:'+mime+';base64,'+readFileSync(new URL(path,root)).toString('base64'));
}
writeFileSync(new URL('Documentation/References/GoldieLoss.html',root),html);
