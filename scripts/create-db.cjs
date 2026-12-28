const {Client, escapeIdentifier} = require('pg');
const e = process.env;
const client = new Client({host:'127.0.0.1',port:Number(e.POSTGRES_PORT),database:'postgres',user:e.POSTGRES_USER,password:e.POSTGRES_PASSWORD});
(async () => {
  await client.connect();
  const db = e.POSTGRES_DB;
  const result = await client.query('select 1 from pg_database where datname=$1',[db]);
  if (!result.rowCount) await client.query('CREATE DATABASE '+escapeIdentifier(db));
})().catch(err=>{console.error(err.message);process.exitCode=1}).finally(()=>client.end());
