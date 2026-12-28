param([switch]$CheckAlerts)
$ErrorActionPreference='Stop'
$matchId=$null
$traces=(Invoke-RestMethod 'http://127.0.0.1:16686/api/traces?service=jobboard-api&limit=100').data
foreach($trace in $traces){
    foreach($span in $trace.spans){
        if($span.tags.key -match 'url|path|user|token|password|header|email|key' -or $span.logs.Count){throw 'Unexpected telemetry fields'}
    }
    $client=$trace.spans | Where-Object operationName -eq 'resume.http' | Select-Object -First 1
    if(!$client){continue}
    $server=$trace.spans | Where-Object {$_.references.spanID -contains $client.spanID -and $trace.processes.($_.processID).serviceName -eq 'jobboard-resume'}
    $api=$trace.spans | Where-Object {$_.spanID -eq $client.references[0].spanID -and $trace.processes.($_.processID).serviceName -eq 'jobboard-api'}
    if($api -and $server -and $server[0].traceID -eq $client.traceID){$matchId=$client.traceID}
}
if(!$matchId){throw 'Missing cross-service trace'}
"Trace $matchId"
$targets=(Invoke-RestMethod http://127.0.0.1:9090/api/v1/targets).data.activeTargets
if(@($targets | Where-Object health -eq up).Count -ne 2){throw 'Expected two healthy targets'}
$targets | ForEach-Object {$_.labels.job}
foreach($metric in 'jb_ready','jb_cpu_seconds_total','jb_memory_bytes','jb_duration_seconds_count','jb_errors_total','jb_active'){
    $series=(Invoke-RestMethod "http://127.0.0.1:9090/api/v1/query?query=$metric").data.result
    if($series.Count -ne 2){throw "Missing series for $metric"}
    foreach($s in $series){
        if($metric -eq 'jb_ready' -and $s.value[1] -ne '1'){throw 'Dependency unavailable'}
        "$metric $($s.metric.job) $($s.value[1])"
    }
}
if($CheckAlerts){
    $messages=(Invoke-RestMethod http://127.0.0.1:8025/api/v1/messages).messages
    foreach($rule in 'Unavailable resume','Errors api','Latency api'){
        $events=$messages | Where-Object {$_.Subject.Contains($rule)}
        $start=$events | Where-Object Subject -Match 'FIRING' | Select-Object -First 1
        $end=$events | Where-Object Subject -Match 'RESOLVED' | Select-Object -First 1
        if(!$start -or !$end -or $end.Created -le $start.Created){throw "Incomplete alert cycle for $rule"}
        "$rule $($start.Created) -> $($end.Created)"
    }
}
