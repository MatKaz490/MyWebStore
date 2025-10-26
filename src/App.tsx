import { useEffect, useState } from "react";
import { getPing, getProducts } from "./lib/api";
export default function App(){
  const [ping,setPing]=useState<any>(null), [prods,setProds]=useState<any[]>([]), [err,setErr]=useState("");
  useEffect(()=>{ Promise.all([getPing(),getProducts()]).then(([p,ps])=>{setPing(p);setProds(ps);}).catch(e=>setErr(String(e))); },[]);
  return (<div style={{fontFamily:"system-ui",padding:24,maxWidth:900,margin:"0 auto"}}>
    <h1>WebStore.Client</h1>{err && <pre style={{color:"crimson"}}>{err}</pre>}
    <h3>Ping</h3><pre>{ping?JSON.stringify(ping,null,2):"..."}</pre>
    <h3>Products</h3><pre>{prods.length?JSON.stringify(prods,null,2):"brak danych"}</pre></div>);
}
