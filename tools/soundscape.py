"""Génère les sons locaux de la vallée en PCM mono, sans banque de sons."""
import array
import math
import random
import sys
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "UnityProject/Assets/Game/Resources/Audio"
RATE = 22050
TAU = math.tau


def note(buf, start, hz, length, gain, bend=0):
    for i in range(int(RATE * length)):
        t = i / RATE
        phase = TAU * t * (hz + bend * t)
        env = min(1, t * 160) * math.exp(-6 * t / length) * min(1, (length - t) * 80)
        buf[(int(start * RATE) + i) % len(buf)] += gain * env * (
            math.sin(phase) + .25 * math.sin(phase * 2.01) + .08 * math.sin(phase * 3.98))


def render(name, seconds, seed):
    rng = random.Random(seed)
    n = int(seconds * RATE)
    samples = [0.] * n
    if name in ("River", "Pass", "Rain", "Bamboo", "Step", "Wood"):
        low, high = {"River": (.03, .42), "Pass": (.004, .036),
                     "Rain": (.21, .83), "Bamboo": (.08, .25),
                     "Step": (.02, .18), "Wood": (.03, .3)}[name]
        slow = fast = 0.
        noise = [rng.uniform(-1, 1) for _ in range(n)]
        # Préchauffer les filtres avec la fin de la même période.
        for i in range(-min(n, RATE), n):
            fast += high * (noise[i] - fast)
            slow += low * (noise[i] - slow)
            if i < 0:
                continue
            p = TAU * i / n
            env = .72 + .18 * math.sin(3*p) + .09 * math.sin(7*p)
            if seconds < 1:
                env = min(1, i/80) * math.exp(-7*i/n)
            samples[i] = (fast - slow) * env
        peak = max(map(abs,samples))
        samples = [v * .16 / peak for v in samples]
    if name in ("River","Rain","Bamboo"):
        for _ in range({"River": 115, "Rain": 380, "Bamboo": 14}[name]):
            hz = rng.uniform(650,1800)
            if name == "Bamboo":
                note(samples,rng.random()*seconds,rng.choice([392,523,587,784]),.65,.035)
            else:
                note(samples,rng.random()*seconds,hz,.09,rng.uniform(.01,.05),hz*3)
    elif name == "Pass":
        for f in (196,294,392):
            note(samples,rng.random()*seconds,f,4,.025)
    elif name == "Festival":
        for i, f in enumerate([392,494,587,659,784,659,587,494,440,587,659,880,784,659,494,440,
                               392,494,587,784,988,784,659,587,440,494,587,659,494,440,392,0]):
            if f:
                note(samples,i/2,f,1.25,.32)
            if not i%2:
                note(samples,i/2,196 if i%8<4 else 147,1.8,.23)
    else:
        for i, f in enumerate({"Step":[96], "Wood":[212,315], "Collect":[523,784],
                              "Confirm":[392,494,587], "Error":[294,247]}[name]):
            note(samples,i*.075,f,seconds*.55,.25,-f*.2)
    assert max(map(abs,samples)) < .98
    if seconds >= 8:
        assert abs(samples[0]-samples[-1]) <= max(abs(x-y) for x,y in zip(samples,samples[1:]))
    pcm = array.array("h",(round(v*32767) for v in samples))
    if sys.byteorder != "little":
        pcm.byteswap()
    with wave.open(str(ROOT / (name + ".wav")), "wb") as out:
        out.setparams((1,2,RATE,0,"NONE","PCM"))
        out.writeframes(pcm.tobytes())
    print(name,len(pcm),round(max(map(abs,samples)),3))


if __name__ == "__main__":
    ROOT.mkdir(exist_ok=True)
    for i,name in enumerate(["River","Bamboo","Pass","Rain","Festival","Step","Wood","Collect","Confirm","Error"]):
        render(name,16 if i<5 else (.18 if name=="Step" else .6),500+i)
