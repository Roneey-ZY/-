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
   const book=XLSX.utils.book_new()
   XLSX.utils.book_append_sheet(book,XLSX.utils.aoa_to_sheet([['竞赛名称'],['示例']]))
   importBox();await readFile(new File([XLSX.write(book,{type:'array',bookType:'xlsx'})],'test.xlsx'))
   if(pending.length!==1)throw Error('Excel')
   chrome.webview.postMessage('PASS '+mode+' / SQLite / V3.1 / integrity / rollback / Excel / 16 pages')
 }catch(e){chrome.webview.postMessage(String(e)+' '+e.stack)}
})()
