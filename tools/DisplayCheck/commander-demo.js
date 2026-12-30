// Offline exercise only. Not included in the live application.
const exercise={
 room:'Übung',admin:true,self:'1',members:[
  ['Entrophie','Captain',99,98],['Piepey','Copilot',98,95],['Raven','Engineer',82,94],['Shadow','Medic',99,97]
 ].map(([name,role,health,oxygen],i)=>({id:String(i+1),name,role,online:true,ready:i!==2,data:{medic:{health,oxygen}}})),
 tasks:[],round:1,
 plan:{session:'exercise',revision:0,ship:'rsi_galaxy',module:'',moduleAt:-1,mode:'normal',muster:-1,
 orders:[['1',38,'Pilot'],['2',22,'Copilot'],['3',3,'Engineer']].map(([member,point,role])=>({member,point,role,status:'Besetzt',job:''})),
 marks:[],profiles:[]}
};
const savedExercise=new Map();
postCommander=async e=>{
 const p=exercise.plan;
 if(e.revision!==p.revision)return false;
 const key=s=>[p.ship,p.module,p.moduleAt,s].join('/');
 const copy=os=>os.map(o=>({...o,status:'Zugewiesen'}));
 switch(e.op){
  case 'select':Object.assign(p,{ship:e.ship,marks:[],orders:[],module:'',moduleAt:-1,mode:'normal',muster:-1});break;
  case 'assign':
   if(p.orders.some(o=>o.member!==e.member&&o.point===e.point)){exercise.feedback='Station bereits vergeben';return true}
   p.orders=p.orders.filter(o=>o.member!==e.member).concat({member:e.member,point:e.point,role:e.role,job:e.value,status:'Zugewiesen'});break;
  case 'report':p.orders.find(o=>o.member===exercise.self).status=e.value;break;
  case 'release':p.orders=p.orders.filter(o=>o.member!==e.member);break;
  case 'mark':p.marks=p.marks.filter(m=>m.point!==e.point||m.kind!==e.value).concat({point:e.point,kind:e.value,by:'Entrophie'});break;
  case 'clear':p.marks=p.marks.filter(m=>m.point!==e.point);break;
  case 'combat':case 'evac':case 'normal':p.mode=e.op;p.muster=e.point??-1;break;
  case 'module':p.module=e.value;p.moduleAt=e.point;break;
  case 'save':savedExercise.set(key(e.value),copy(p.orders));break;
  case 'delete':savedExercise.delete(key(e.value));break;
  case 'restore':p.orders=copy(savedExercise.get(key(e.value)));p.mode=e.value==='Gefecht'?'combat':'normal';p.muster=-1;break;
  default:return false;
 }
 p.profiles=['Flug','Gefecht','Industrie','Rettung'].filter(x=>savedExercise.has(key(x)));
 p.revision++;exercise.feedback='';simulation();return true
};
testModel='Galaxy';remote();commander44.open();
