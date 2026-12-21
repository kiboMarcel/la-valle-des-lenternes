"""Contrôles de conception indépendants du moteur. Python 3.9+, sans dépendance."""
from pathlib import Path
from itertools import product, permutations
import json
import sys

if not __debug__:
    sys.exit("Exécuter sans option -O.")
root = Path(__file__).resolve().parents[1]
def read(name):
    return json.loads((root / "content" / (name + ".json")).read_text(encoding="utf8"))

b = read("balance")
items = b["buildings"]
assert len(items)==9 and b["resources"]==["bois","pierre","fibre"]
assert len(b["yield"])==len(b["initial"])==3
assert all(type(n)==int and n>0 for n in b["yield"])
for item in items.values():
    assert len(item["cost"])==3 and all(type(n)==int and 0<=n<=b["limit"] for n in item["cost"])

def journey(order):
    stock = b["initial"].copy()
    stage = 0
    history = []
    for key in order:
        item = items[key]
        assert stage >= item["gate"]
        for i, cost in enumerate(item["cost"]):
            amount = b["yield"][i]
            count = max(0, (cost - stock[i] + amount - 1)//amount)
            stock[i] = min(b["limit"],stock[i]+amount*count)-cost
            assert 0<=stock[i]<=b["limit"]
        if key in ("B01","B02","B03"):
            stage += 1
            assert key == f"B0{stage}"
        history.append(stock.copy())
    assert stage == 3
    return history

assert journey(["B01","B02","B03"])==[[2,1,0],[2,1,0],[0,0,0]]
for group1 in permutations(["B04","B05","U01"]):
    for group2 in permutations(["B06","U02"]):
        journey(["B01",*group1,"B02",*group2,"B03","U03"])
print("Économie OK — parcours témoin et 12 ordres avec achats facultatifs au plus tôt.")

m=read("map")
zones={}
for i,(x0,y0,x1,y1) in enumerate(m["areas"]):
    for x,y in product(range(x0,x1+1),range(y0,y1+1)):
        assert (x,y) not in zones
        zones[x,y]=i
occupied=set()
targets=set(map(tuple,m["points"].values()))
for x,y in m["anchors"].values():
    cells={(x+i,y+j) for i,j in product(range(2),repeat=2)}
    assert not occupied & cells and cells<=zones.keys()
    occupied.update(cells)
    targets.add((x,y+2))
gates=set()
for i,pair in enumerate(m["gates"]):
    a,c=map(tuple,pair)
    assert zones[a]==i and zones[c]==i+1 and sum(abs(u-v) for u,v in zip(a,c))==1
    gates.update([(a,c),(c,a)])
    targets.update([a,c])
assert targets<=zones.keys() and not occupied & targets
for stage in range(3):
    stack=[tuple(m["points"]["place"])]
    reached=set(stack)
    while stack:
        x,y=stack.pop()
        for p in ((x-1,y),(x+1,y),(x,y-1),(x,y+1)):
            if p in occupied or p in reached or zones.get(p,99)>stage:
                continue
            if zones[p]!=zones[x,y] and ((x,y),p) not in gates:
                continue
            reached.add(p)
            stack.append(p)
    assert reached=={p for p in zones if zones[p]<=stage}-occupied
    print(f"Carte OK — {stage+1} zone(s), {len(reached)} cases accessibles, parcelles pleines.")

g=read("mirrors")
def wins(state):
    mirrors=dict(zip(map(tuple,g["mirrors"]),state))
    x,y=g["entry"]
    dx,dy=g["direction"]
    seen=set()
    while 0<=x<g["size"] and 0<=y<g["size"]:
        key=x,y,dx,dy
        if key in seen:
            return False
        seen.add(key)
        tile=mirrors.get((x,y))
        if tile=="slash":
            dx,dy=-dy,-dx
        elif tile=="backslash":
            dx,dy=dy,dx
        x,y=x+dx,y+dy
    return [x,y]==g["exit"]
solutions=[list(s) for s in product(("slash","backslash"),repeat=3) if wins(s)]
assert solutions==[g["solution"]] and not wins(g["initial"])
assert sum(x!=y for x,y in zip(g["initial"],g["solution"]))==3
print("Miroirs OK — une solution sur huit, en trois changements.")
