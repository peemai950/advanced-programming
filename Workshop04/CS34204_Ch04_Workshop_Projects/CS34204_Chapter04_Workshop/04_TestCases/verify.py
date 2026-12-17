from pathlib import Path
import json, os, shutil, subprocess, sys
ROOT = Path(__file__).resolve().parent.parent
if not shutil.which("dotnet"):
    print("BLOCKED: .NET SDK not found. Install a compatible SDK.")
    sys.exit(2)
env = dict(os.environ, DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1", DOTNET_CLI_UI_LANGUAGE="en", DOTNET_SYSTEM_GLOBALIZATION_INVARIANT="1")
def run(args, cwd, data=None):
    return subprocess.run(args,cwd=cwd,input=data,text=True,capture_output=True,env=env,timeout=180)
def norm(s):
    return "\n".join(x.rstrip() for x in s.strip("\r\n").splitlines())
projects = [ROOT/"01_Starter", *sorted((ROOT/"02_StageCode").iterdir()), ROOT/"03_Completed"]
results=[]
cases=json.loads((ROOT/"04_TestCases/TestCases.json").read_text(encoding="utf-8"))
for d in projects:
    name=str(d.relative_to(ROOT))
    try:
        b=run(["dotnet","build","--nologo"],d)
        if b.returncode:
            results.append({"project":name,"status":"BUILD_FAIL","details":b.stdout+b.stderr}); continue
        if d.name in ("W15","03_Completed"):
            tests=[(c["input"]+"\n", "STUDENT SCORE PROCESSING\nEnter scores separated by commas.\nScores: "+c["expected_after_prompt"]) for c in cases]
        else:
            tests=[(None,(d/"ExpectedOutput.txt").read_text(encoding="utf-8"))]
        for i,(data,exp) in enumerate(tests,1):
            r=run(["dotnet","run","--no-build"],d,data)
            ok=r.returncode==0 and norm(r.stdout)==norm(exp)
            results.append({"project":name,"case":i,"status":"PASS" if ok else "FAIL","actual":r.stdout,"expected":exp,"stderr":r.stderr})
    except (OSError,subprocess.TimeoutExpired) as e:
        results.append({"project":name,"status":"ERROR","details":str(e)})
(ROOT/"04_TestCases/runtime_report.json").write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding="utf-8")
for r in results: print(r["project"],r.get("case",""),r["status"])
sys.exit(0 if all(r["status"]=="PASS" for r in results) else 1)
