;(async()=>{
 try{
   if(blocked)throw Error(blocked)
   const mode=raw?'reopen':'new'
   if(!raw){
     const f={format:'jingyinli',schema:1,version:'3.1',created:stamp(),payload:{records:[{n:'离线测试',s:7,p:3,rank:'省级',year:'2026–27',t:'2027-01-11'}],prefs:{'v3goal2026–27':'25'},layout:'list'}}
     const t=JSON.stringify({...f,checksum:digest(f)})
     previewRestore(await decode(t));document.querySelector('#confirmRestore').click()
     let rejected=false
     try{await decode(t.replace('离线测试','已修改'))}catch(e){rejected=true}
     if(!rejected)throw Error('checksum')
   }
   if(data.length!==1||points()!==3||events.length!==1||view!=='list')throw Error('migration')
   for(const id of [0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15])go(id)
   if(!commit({...db.current,layout:'cards'},'修改视图'))throw Error(modal.innerText)
   previewRestore(db.history[0]);document.querySelector('#confirmRestore').click()
   if(view!=='list'||!JSON.parse(vault.Load()).current.prefs['v3goal2026–27'])throw Error('restore')
   const sample='iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII='
   const id=vault.Put(sample,'')
   if(vault.ReadCertificate(id)!==sample)throw Error('image mismatch')
   let bad=false
   try{vault.Put('bm90YW5pbWFnZQ==','')}catch{bad=true}
   if(!bad)throw Error('invalid image accepted')
   go(16);edit(0)
   draft=[{name:'测试证书.png',id}];f.requestSubmit()
   if(!data[0].certs||data[0].certs[0].id!==id)throw Error('certificate association '+modal.innerText)
   const full=await encode(db.current)
   if(JSON.parse(full).attachments[id]!==sample)throw Error('attachment not exported')
   const restored=await decode(full)
   if(restored.payload.records[0].certs[0].id!==id)throw Error('attachment not restored')
   let z=due({days:[0,3]},'2026-12-31',[{i:0,d:'2027-01-03'},{i:0,d:'2027-01'},{i:1,d:'2026-12-31'}],[{s:3},{s:7}])
   if(z.length!==1||!lastDaily)throw Error('reminder rules or daily backup')
   const msg=stamp()
   if(!vault.Once(day(0),msg)||vault.Once(day(0),msg))throw Error('notification duplicate')
   go(17);alarms.requestSubmit()
   if(!db.current.alarm.enabled)throw Error('alarm settings')
   go(16)
   if(!content.innerText.includes('管理 1 份'))throw Error('certificate view')
   if(!commit({...db.current,layout:'list'},'保存'))throw Error('commit')

   const book=XLSX.utils.book_new()
   XLSX.utils.book_append_sheet(book,XLSX.utils.aoa_to_sheet([['竞赛名称'],['示例']]))
   importBox();await readFile(new File([XLSX.write(book,{type:'array',bookType:'xlsx'})],'test.xlsx'))
   if(pending.length!==1)throw Error('Excel')
   chrome.webview.postMessage('PASS '+mode+' / SQLite / V3.1 / integrity / rollback / Excel / 18 pages / files / daily / alerts')
 }catch(e){chrome.webview.postMessage(String(e)+' '+e.stack)}
})()
