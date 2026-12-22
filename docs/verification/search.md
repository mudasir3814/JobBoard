# M4 discovery baseline • T091 • SC-05

One anonymous Chrome 158.0.8127.109 session, headless on Windows 11 Home 10.0.26300, Intel Core Ultra 7 155U (14 logical CPUs), 16,246,392 KiB visible RAM. Local PostgreSQL 17 in Docker Desktop. Vite production bundle served over HTTPS loopback on port 5273, API on 7143 in Development. One browser context at 1440 × 900, one active user, no network or CPU throttling. Local certificate errors allowed in the test context. Initial unmeasured navigation warmed API and database. Normal HTTP cache retained across trials, public data responses use no-store.

Start 2026-12-22T18:59:03.829Z and end 2026-12-22T19:05:13.268Z. The fixture clock is fixed at 2026-12-22T00:00:00Z. Live availability uses the system clock, which crossed Karachi midnight during testing. All synthetic open deadlines were at least 30 days from the anchor. No benchmark match changed at midnight.

## Dataset and comparisons

Use the README opt-in seed. DiscoverySeed v1 uses deterministic keys b04d2026-0400-4000-8000- plus twelve decimal digits from 000000000000 through 000000001027. The original posting date at key zero anchors all dates on repeat. Six companies and categories, four job types and five cities. There were 1,028 synthetic records including 1,024 open, one closed, one deleted, one removed and one expired. The unfiltered development query also included four pre-existing open postings. Fixture checksum acb192f093d4d2a40ffd49e5500c1630 over the sorted fields below. No user-created row was changed.

Retain the same development snapshot and fixture anchor for comparisons. Recheck checksum, visible counts, clock and query plans. Reproduce these conditions on a separate local snapshot if the dataset ages. Record deviations and avoid comparing different match sets.

## Observations

Each group used 100 sequential actions. Elapsed milliseconds include input or navigation, network, React rendering and two animation frames after the expected result count, card count, category control and applicable page indicator appeared. The wait before each trial is excluded. Navigation trials started 1060 ms after the prior result, others 530 ms after it, keeping the existing limiter enabled. The threshold is 95 observations at or below 3000 ms in each group. Failures count as misses. Durations are rounded to the nearest millisecond, percentiles use nearest rank.

| Group | Trials | Within 3 s | Median ms | p95 ms | Max ms |
|---|---:|---:|---:|---:|---:|
| load | 100 | 100 | 94 | 118 | 142 |
| search | 100 | 100 | 115 | 128 | 151 |
| filter | 100 | 100 | 111 | 128 | 132 |
| sort | 100 | 100 | 54 | 62 | 75 |
| paging | 100 | 100 | 98 | 105 | 122 |

1. Navigate to /jobs?q=orbit for 25 matches and 12 visible cards.
2. Alternate synthetic vacancy (1,024) and orbit (25).
3. Alternate Lahore (5) and no location (25) with orbit.
4. Alternate salary and deadline on 25 matches.
5. Alternate Next and Previous between pages two and one, 12 cards each.

### Individual measurements

```csv
trial,load,search,filter,sort,paging
1,142,151,132,59,99
2,124,114,130,67,93
3,103,106,108,57,102
4,95,118,120,51,101
5,127,128,98,46,96
6,93,122,127,55,93
7,94,120,105,47,106
8,106,117,116,56,102
9,94,126,97,52,98
10,94,125,126,48,93
11,96,123,102,55,104
12,93,116,129,59,98
13,103,108,128,49,96
14,102,103,112,62,92
15,93,113,107,58,97
16,89,122,119,49,105
17,103,106,115,59,99
18,102,116,114,50,95
19,103,126,92,60,122
20,79,115,116,55,102
21,125,94,96,45,98
22,105,123,124,53,93
23,103,118,103,60,104
24,104,114,115,48,97
25,96,108,94,45,93
26,93,103,105,57,105
27,86,97,99,52,100
28,83,93,112,58,94
29,97,106,110,47,105
30,90,147,103,57,98
31,118,107,101,49,92
32,103,118,129,57,98
33,84,115,125,62,93
34,82,94,118,54,103
35,84,122,97,45,98
36,84,119,124,53,92
37,83,100,102,45,102
38,81,115,118,53,94
39,94,99,113,45,104
40,103,123,113,55,98
41,97,98,111,47,94
42,96,129,125,56,104
43,94,109,106,64,97
44,110,101,116,57,94
45,95,97,95,49,90
46,87,127,107,55,99
47,94,117,100,49,95
48,93,127,128,56,93
49,103,106,106,47,106
50,89,119,117,55,100
51,103,124,99,50,94
52,101,102,123,59,102
53,100,114,102,49,97
54,101,112,93,60,78
55,80,125,108,53,101
56,92,119,117,57,97
57,92,95,113,50,91
58,91,108,125,60,92
59,89,101,105,51,103
60,112,117,117,61,99
61,109,94,97,54,96
62,90,119,128,61,102
63,119,115,94,52,98
64,87,111,106,58,96
65,81,109,119,47,103
66,81,118,116,55,98
67,91,97,98,46,94
68,107,111,110,52,92
69,82,108,108,47,106
70,112,105,119,55,99
71,108,134,101,49,93
72,87,112,127,60,104
73,81,107,109,52,106
74,92,117,120,60,102
75,92,97,98,52,96
76,103,110,111,58,91
77,88,108,106,51,102
78,81,118,117,75,96
79,96,115,110,50,105
80,80,111,118,60,100
81,90,120,97,53,95
82,98,117,122,61,103
83,100,129,119,52,100
84,83,114,114,43,95
85,96,111,109,54,93
86,93,125,117,47,103
87,93,119,97,55,100
88,95,115,110,47,92
89,82,94,107,57,103
90,83,123,99,50,97
91,95,116,126,61,105
92,79,127,106,67,105
93,89,107,106,60,99
94,86,123,119,55,94
95,85,103,98,52,89
96,117,117,111,44,84
97,102,94,92,53,96
98,83,105,117,58,103
99,95,103,101,53,96
100,90,118,113,57,92
```

## PostgreSQL evidence

For the representative first-page projection, PostgreSQL scanned Jobs sequentially for orbit (2.408 ms) and used IX_Jobs_PostedAt_Id for en (0.453 ms). The existing trigram indexes remain available. This sample did not justify adding indexes. These are database times only.

```sql
SELECT count(*),count(*) FILTER (WHERE j."Id"::text LIKE 'b04d2026-0400-4000-8000-%'),count(*) FILTER (WHERE j."Description" ILIKE '%orbit%'),count(*) FILTER (WHERE j."Description" ILIKE '%orbit%' AND j."Location"='Lahore') FROM "Jobs" j JOIN "Companies" c ON c."UserId"=j."CompanyId" JOIN "AspNetUsers" a ON a."Id"=c."UserId" JOIN "Categories" k ON k."Id"=j."CategoryId"
WHERE j."State"='Open' AND a."State"='Active' AND j."DeadlineDate">=(now() AT TIME ZONE 'Asia/Karachi')::date;
SELECT count(*),md5(string_agg(concat_ws('|',j."Id",j."Title",j."Description",c."Name",k."Name",j."Location",j."JobType",j."MinSalary",j."MaxSalary",j."RequiredSkills",j."PostedAt",j."DeadlineDate",j."State"),E'\n' ORDER BY j."Id"))
FROM "Jobs" j JOIN "Companies" c ON c."UserId"=j."CompanyId" JOIN "Categories" k ON k."Id"=j."CategoryId" WHERE j."Id"::text LIKE 'b04d2026-0400-4000-8000-%';
EXPLAIN (ANALYZE,BUFFERS) SELECT j."Id",j."Title",c."Name" FROM "Jobs" j JOIN "Companies" c ON c."UserId"=j."CompanyId" JOIN "AspNetUsers" a ON a."Id"=c."UserId" JOIN "Categories" k ON k."Id"=j."CategoryId"
WHERE j."State"='Open' AND a."State"='Active' AND j."DeadlineDate">=(now() AT TIME ZONE 'Asia/Karachi')::date AND (j."Title" ILIKE '%orbit%' OR j."Description" ILIKE '%orbit%' OR c."Name" ILIKE '%orbit%') ORDER BY j."PostedAt" DESC,j."Id" LIMIT 12;
EXPLAIN (ANALYZE,BUFFERS) SELECT j."Id",j."Title",c."Name" FROM "Jobs" j JOIN "Companies" c ON c."UserId"=j."CompanyId" JOIN "AspNetUsers" a ON a."Id"=c."UserId" JOIN "Categories" k ON k."Id"=j."CategoryId"
WHERE j."State"='Open' AND a."State"='Active' AND j."DeadlineDate">=(now() AT TIME ZONE 'Asia/Karachi')::date AND (j."Title" ILIKE '%en%' OR j."Description" ILIKE '%en%' OR c."Name" ILIKE '%en%') ORDER BY j."PostedAt" DESC,j."Id" LIMIT 12;
```

```text
Limit  (cost=96.47..96.50 rows=12 width=78) (actual time=2.342..2.347 rows=12 loops=1)
  Buffers: shared hit=76
  ->  Sort  (cost=96.47..96.52 rows=22 width=78) (actual time=2.341..2.345 rows=12 loops=1)
        Sort Key: j."PostedAt" DESC, j."Id"
        Sort Method: top-N heapsort  Memory: 26kB
        Buffers: shared hit=76
        ->  Nested Loop  (cost=18.18..95.98 rows=22 width=78) (actual time=0.063..2.311 rows=25 loops=1)
              Buffers: shared hit=73
              ->  Nested Loop  (cost=18.02..93.99 rows=22 width=94) (actual time=0.054..2.291 rows=25 loops=1)
                    Join Filter: (c."UserId" = a."Id")
                    Buffers: shared hit=61
                    ->  Hash Join  (cost=17.88..91.93 rows=22 width=126) (actual time=0.046..2.268 rows=25 loops=1)
                          Hash Cond: (j."CompanyId" = c."UserId")
                          Join Filter: ((j."Title" ~~* '%orbit%'::text) OR (j."Description" ~~* '%orbit%'::text) OR (c."Name" ~~* '%orbit%'::text))
                          Rows Removed by Join Filter: 1003
                          Buffers: shared hit=49
                          ->  Seq Scan on "Jobs" j  (cost=0.00..71.36 rows=1029 width=194) (actual time=0.013..0.408 rows=1028 loops=1)
                                Filter: (("State" = 'Open'::text) AND ("DeadlineDate" >= ((now() AT TIME ZONE 'Asia/Karachi'::text))::date))
                                Rows Removed by Filter: 10
                                Buffers: shared hit=48
                          ->  Hash  (cost=13.50..13.50 rows=350 width=48) (actual time=0.013..0.013 rows=11 loops=1)
                                Buckets: 1024  Batches: 1  Memory Usage: 9kB
                                Buffers: shared hit=1
                                ->  Seq Scan on "Companies" c  (cost=0.00..13.50 rows=350 width=48) (actual time=0.006..0.008 rows=11 loops=1)
                                      Buffers: shared hit=1
                    ->  Memoize  (cost=0.15..0.18 rows=1 width=16) (actual time=0.001..0.001 rows=1 loops=25)
                          Cache Key: j."CompanyId"
                          Cache Mode: logical
                          Hits: 19  Misses: 6  Evictions: 0  Overflows: 0  Memory Usage: 1kB
                          Buffers: shared hit=12
                          ->  Index Scan using "PK_AspNetUsers" on "AspNetUsers" a  (cost=0.14..0.17 rows=1 width=16) (actual time=0.001..0.001 rows=1 loops=6)
                                Index Cond: ("Id" = j."CompanyId")
                                Filter: ("State" = 'Active'::text)
                                Buffers: shared hit=12
              ->  Memoize  (cost=0.16..0.22 rows=1 width=16) (actual time=0.001..0.001 rows=1 loops=25)
                    Cache Key: j."CategoryId"
                    Cache Mode: logical
                    Hits: 19  Misses: 6  Evictions: 0  Overflows: 0  Memory Usage: 1kB
                    Buffers: shared hit=12
                    ->  Index Only Scan using "PK_Categories" on "Categories" k  (cost=0.15..0.21 rows=1 width=16) (actual time=0.002..0.002 rows=1 loops=6)
                          Index Cond: ("Id" = j."CategoryId")
                          Heap Fetches: 6
                          Buffers: shared hit=12
Planning:
  Buffers: shared hit=34 dirtied=1
Planning Time: 1.555 ms
Execution Time: 2.408 ms
Limit  (cost=0.73..7.09 rows=12 width=78) (actual time=0.348..0.426 rows=12 loops=1)
  Buffers: shared hit=66
  ->  Nested Loop  (cost=0.73..542.82 rows=1024 width=78) (actual time=0.347..0.424 rows=12 loops=1)
        Buffers: shared hit=66
        ->  Nested Loop  (cost=0.57..515.76 rows=1024 width=94) (actual time=0.337..0.402 rows=12 loops=1)
              Buffers: shared hit=54
              ->  Nested Loop  (cost=0.43..280.21 rows=1029 width=210) (actual time=0.077..0.127 rows=16 loops=1)
                    Buffers: shared hit=22
                    ->  Index Scan using "IX_Jobs_PostedAt_Id" on "Jobs" j  (cost=0.28..253.75 rows=1029 width=194) (actual time=0.071..0.096 rows=16 loops=1)
                          Filter: ("DeadlineDate" >= ((now() AT TIME ZONE 'Asia/Karachi'::text))::date)
                          Buffers: shared hit=6
                    ->  Memoize  (cost=0.15..0.18 rows=1 width=16) (actual time=0.001..0.001 rows=1 loops=16)
                          Cache Key: j."CompanyId"
                          Cache Mode: logical
                          Hits: 8  Misses: 8  Evictions: 0  Overflows: 0  Memory Usage: 1kB
                          Buffers: shared hit=16
                          ->  Index Scan using "PK_AspNetUsers" on "AspNetUsers" a  (cost=0.14..0.17 rows=1 width=16) (actual time=0.001..0.001 rows=1 loops=8)
                                Index Cond: ("Id" = j."CompanyId")
                                Filter: ("State" = 'Active'::text)
                                Buffers: shared hit=16
              ->  Index Scan using "PK_Companies" on "Companies" c  (cost=0.15..0.22 rows=1 width=48) (actual time=0.017..0.017 rows=1 loops=16)
                    Index Cond: ("UserId" = j."CompanyId")
                    Filter: ((j."Title" ~~* '%en%'::text) OR (j."Description" ~~* '%en%'::text) OR ("Name" ~~* '%en%'::text))
                    Rows Removed by Filter: 0
                    Buffers: shared hit=32
        ->  Memoize  (cost=0.16..0.22 rows=1 width=16) (actual time=0.001..0.001 rows=1 loops=12)
              Cache Key: j."CategoryId"
              Cache Mode: logical
              Hits: 6  Misses: 6  Evictions: 0  Overflows: 0  Memory Usage: 1kB
              Buffers: shared hit=12
              ->  Index Only Scan using "PK_Categories" on "Categories" k  (cost=0.15..0.21 rows=1 width=16) (actual time=0.002..0.002 rows=1 loops=6)
                    Index Cond: ("Id" = j."CategoryId")
                    Heap Fetches: 6
                    Buffers: shared hit=12
Planning:
  Buffers: shared hit=20
Planning Time: 0.624 ms
Execution Time: 0.453 ms
```

## Measurement runner

Use the same ports and an ignored .local directory with Playwright Core 1.66.1 installed. Run this as .local/benchmark.cjs with Node from the repository root. It writes local timings only.

```js
const {chromium}=require('playwright-core')
const fs=require('node:fs')
const base='https://localhost:5273/jobs?q=orbit'
;(async()=>{
const b=await chromium.launch({channel:'chrome'})
try{
 const page=await b.newPage({ignoreHTTPSErrors:true,viewport:{width:1440,height:900}})
 const results={browser:b.version(),start:new Date(),groups:{}}
 page.setDefaultTimeout(5500)
 const sleep=ms=>new Promise(r=>setTimeout(r,ms))
 const ready=async(total,number=1)=>{
   await page.waitForFunction(({total,number})=>document.querySelector('[data-total]')?.dataset.total===String(total)&&
     document.querySelectorAll('.vacancy').length===Math.min(12,total)&&
     document.querySelector('[aria-label="Results pages"] span')?.textContent.startsWith('Page '+number+' ')!==false&&
     document.querySelector('[name=categoryId] option:nth-child(2)'),{total,number})
   await page.evaluate(()=>new Promise(resolve=>requestAnimationFrame(()=>requestAnimationFrame(()=>resolve(true)))))
 }
 await page.goto(base)
 await ready(25)
 const trials=async(name,run)=>{
   const items=results.groups[name]=[]
   for(let i=0;i<100;i++){
     await sleep(name==='load'?1060:530)
     const start=performance.now()
     try{
       await run(i)
       items.push(Math.round(performance.now()-start))
     }catch(e){items.push(null);console.log(name,i,e.message.slice(0,80));if(items.filter(x=>x===null).length>5)throw e}
     if(i%10===9)fs.writeFileSync('.local/m4times.json',JSON.stringify(results))
   }
   const sorted=items.filter(x=>x!==null).sort((a,b)=>a-b)
   console.log(name, sorted.filter(x=>x<=3000).length,sorted[49],sorted[94],sorted.at(-1))
 }
 await trials('load',async()=>{await page.goto(base);await ready(25)})
 await trials('search',async i=>{
   await page.locator('[name=q]').fill(i%2?'orbit':'synthetic vacancy')
   await page.getByRole('button',{name:'Search',exact:true}).click()
   await ready(i%2?25:1024)
 })
 await trials('filter',async i=>{
   await page.locator('[name=location]').fill(i%2?'':'Lahore')
   await page.getByRole('button',{name:'Apply filters'}).click()
   await ready(i%2?25:5)
 })
 await trials('sort',async i=>{
   const response=page.waitForResponse(r=>r.url().includes('/api/v1/jobs?'))
   await page.locator('select').last().selectOption(i%2?'deadline':'salary')
   if(!(await response).ok()) throw Error('sort response')
   await ready(25)
 })
 await trials('paging',async i=>{
   await page.getByRole('button',{name:i%2?'Previous':'Next',exact:true}).click()
   await ready(25,i%2?1:2)
 })
 results.end=new Date()
 fs.writeFileSync('.local/m4times.json',JSON.stringify(results))
}finally{await b.close()}
})().catch(e=>{console.error(e.message.slice(0,300));process.exitCode=1})
```
