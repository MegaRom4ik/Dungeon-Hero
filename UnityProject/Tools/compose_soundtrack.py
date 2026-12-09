"""Render the original Dungeon Hero score and foley. Requires numpy and soundfile."""
from pathlib import Path

import numpy as np
import soundfile as sf

RATE = 24000
TAU = 2 * np.pi
OUT = Path(__file__).resolve().parents[1] / "Assets/Dungeo2D/Resources/Score"
MINOR = (0, 2, 3, 5, 7, 8, 10)
MAJOR = (0, 2, 4, 5, 7, 9, 11)
PHRYGIAN = (0, 1, 3, 5, 7, 8, 10)
DORIAN = (0, 2, 3, 5, 7, 9, 10)

# Tempo, tonic (MIDI), mode, harmonic progression, melody, lead, tension.
SCORES = {
    "Menu": (69, 45, MINOR, (0, 5, 2, 6), (0, 2, 4, 3, 2, 0, 1, -1), "lute", 0),
    "Village": (76, 48, MAJOR, (0, 3, 5, 4), (2, 4, 5, 4, 2, 1, 3, 0), "flute", 0),
    "AshVillage": (61, 43, MINOR, (0, 5, 3, 0), (4, 3, 2, 1, 0, -1, 0, 2), "cello", 0),
    "ForestRoad": (87, 45, DORIAN, (0, 3, 6, 0), (0, 4, 2, 5, 4, 3, 1, 2), "lute", 1),
    "LightForest": (91, 50, DORIAN, (0, 3, 6, 4), (4, 6, 7, 5, 4, 2, 3, 1), "flute", 1),
    "Swamp": (82, 40, PHRYGIAN, (0, 1, 5, 4), (0, 1, 4, 3, 1, 2, 1, -1), "reed", 2),
    "DarkForest": (97, 45, MINOR, (0, 5, 1, 4), (0, 2, 1, 4, 3, 1, 2, -1), "cello", 3),
    "SecretRoom": (86, 46, PHRYGIAN, (0, 2, 1, 0), (1, 4, 2, 1, 0, 2, 1, 0), "glass", 2),
    "Throne": (102, 41, PHRYGIAN, (0, 5, 1, 4), (0, 4, 2, 1, 5, 4, 2, 1), "horn", 4),
    "Dungeon": (108, 38, PHRYGIAN, (0, 1, 3, 1), (0, 1, 2, 4, 1, 5, 2, -1), "glass", 4),
    "CastleField": (111, 45, MINOR, (0, 5, 3, 4), (0, 4, 5, 2, 1, 3, 4, 2), "cello", 4),
    "Marauder": (115, 43, DORIAN, (0, 6, 5, 4), (0, 2, 4, 1, 0, 3, 2, -1), "reed", 5),
    "Bronn": (129, 40, MINOR, (0, 3, 5, 4), (0, 0, 2, 4, 3, 1, 2, -1), "cello", 5),
    "Hope": (74, 45, MAJOR, (0, 3, 5, 4), (0, 2, 4, 3, 2, 0, 1, 0), "flute", 0),
    "Doom": (58, 38, PHRYGIAN, (0, 1, 3, 0), (4, 1, 0, -1, 1, 0, -2, 0), "cello", 1),
}


def samples(seconds):
    return np.arange(max(1, round(seconds * RATE))) / RATE


def taper(t, attack, release):
    return np.minimum(1, t / attack) * np.clip((t[-1] - t) / release, 0, 1)


def voice(midi, duration, instrument):
    t = samples(duration)
    p = TAU * 440 * 2 ** ((midi - 69) / 12) * t
    vibrato = .42 * np.sin(TAU * 4.7 * t) * np.minimum(t * 2, 1)
    if instrument == "lute":
        a = np.sin(p) + .44 * np.sin(2*p) + .24*np.sin(3*p)*np.exp(-t*7) + .12*np.sin(5.01*p)*np.exp(-t*15)
        return a * np.exp(-t*3.2) * taper(t, .006, .13) * .62
    if instrument == "glass":
        a = np.sin(p) + .27*np.sin(2.71*p)*np.exp(-t*2) + .18*np.sin(4.15*p)*np.exp(-t*4)
        return a * np.exp(-t*2.2) * taper(t, .012, .22) * .76
    if instrument == "flute":
        a = np.sin(p+vibrato) + .18*np.sin(2*p+vibrato) + .08*np.sin(3*p)
        return a * taper(t, .11, .22) * (.8+.12*np.sin(TAU*2.1*t))
    if instrument == "horn":
        a = np.sin(p+vibrato*.45) + .46*np.sin(2*p) + .23*np.sin(3*p) + .13*np.sin(4*p)*np.exp(-t*1.5)
        return a * taper(t, .09, .20) * (.78+.16*np.sin(TAU*1.1*t))
    partials = (.55, .30, .18, .11) if instrument == "cello" else (.16, .34, .08, .17)
    a = np.sin(p+vibrato)
    for harmonic, weight in enumerate(partials, 2):
        a += weight * np.sin(harmonic*(p+vibrato*.55))
    return a * taper(t, .11, .18) * (.74+.12*np.sin(TAU*2*t))


def band_noise(t, rng, low, high):
    raw = np.fft.rfft(rng.standard_normal(t.size))
    f = np.fft.rfftfreq(t.size, 1/RATE)
    raw *= (f / np.maximum(low, f))**2 * np.minimum(1, high / np.maximum(1, f))**3
    signal = np.fft.irfft(raw, n=t.size)
    return signal / max(.01, np.std(signal))


def drum(rng, heavy):
    t = samples(.55 if heavy else .27)
    shell = np.sin(TAU*(46*t + 38*(1-np.exp(-t*28))/28))
    skin = band_noise(t, rng, 140, 2300) * np.exp(-t*20)
    return (.86*shell*np.exp(-t*8)+.16*skin if heavy else .24*shell*np.exp(-t*14)+.32*skin) * taper(t,.004,.045)


def render_score(name, spec):
    bpm, root, scale, harmony, motif, lead, tension = spec
    rng = np.random.default_rng(4701+sum(map(ord,name)))
    beat = 60/bpm
    steps = 4 if tension < 8 else 3
    mix = np.zeros((round(16*steps*beat*RATE), 2))

    def pitch(degree, octave=0):
        return root + scale[degree % 7] + 12*(degree//7+octave)

    def place(data, at, gain, pan=0):
        index = (np.arange(data.size) + round(at*RATE)) % mix.shape[0]
        mix[index, 0] += data * gain * np.sqrt((1-pan)/2)
        mix[index, 1] += data * gain * np.sqrt((1+pan)/2)

    exploring = name not in ("Menu", "Marauder", "Bronn", "Hope", "Doom")
    for bar in range(16):
        if exploring and bar in (3, 7, 11):
            # Leave room for location sounds between phrases.
            continue
        at = bar*steps*beat
        chord = harmony[(bar//2)%4]
        if bar == 15:
            chord = 0
        for degree, octv, gain, pan in ((chord,-1,.23,-.17), (chord+4,0,.13,.30), (chord+2,0,.077,-.38)):
            duration = beat*(2.85 if exploring else steps)+.22
            place(voice(pitch(degree,octv),duration,"cello"),at,gain*(.66 if exploring else 1),pan)
        if tension < 2:
            rhythm = (.03, 1.55, 2.55) if bar % 2 == 0 else (.05, 2.16)
        elif tension < 5:
            rhythm = (0, .76, 2, 3.15) if bar % 2 == 0 else (.5, 1.45, 2.75)
        else:
            rhythm = (0, .5, 1.5, 2.4) if bar % 2 == 0 else (.03, 1, 1.75, 2.6)
        if exploring and bar % 4 == 2:
            rhythm = rhythm[:2]
        for i, pos in enumerate(rhythm):
            degree = motif[(bar*2+i)%len(motif)]
            if bar >= 8 and i == len(rhythm)-1:
                degree += 2 if bar % 4 < 2 else -1
            if bar == 15:
                degree = (2,1,0,0)[i]
            dur = min(steps-pos+.18, (1.6 if tension < 2 else 1.05)) * beat
            melody_gain = (.31 if i==0 else .24) * (.86 if exploring else 1)
            place(voice(pitch(degree,1),dur,lead),at+pos*beat,melody_gain,-.11)
            if tension >= 6 and i in (0,2):
                place(voice(pitch(degree+4,0),dur,"horn"),at+pos*beat,.13,.39)
        if tension >= 1:
            pattern = (0, 1, 2, 3) if tension < 3 else np.arange(steps*2)*.5
            if exploring:
                pattern = (0,1.5,2.5) if tension>=3 else (0,2.5)
            for i, pos in enumerate(pattern):
                degree = chord+(0,4,2,4,0,2,4,7)[i%8]
                place(voice(pitch(degree),beat * (.88 if tension<3 else .56),"lute"),
                      at+pos*beat,.105 if i%2 else .17,.35)
        if tension >= 2 and (not exploring or bar%2==0):
            rhythm = (0,) if tension < 4 else (0,2) if tension < 6 else (0,1.5,2.5)
            for i, pos in enumerate(rhythm):
                place(drum(rng, i==0 or tension>=6),at+pos*beat,(.20+tension*.022)*(.50 if exploring else 1),0)
            if tension>=5:
                for pos in (1, 1.75, 2.75):
                    place(drum(rng,False),at+pos*beat,.19,-.4)

    dry = mix.copy()
    for delay, gain in ((.041,.16),(.077,.12),(.127,.10),(.193,.06),(.31,.04)):
        mix += np.roll(dry[:,::-1],round(delay*RATE),axis=0)*gain
    mix = np.tanh(mix*1.06)
    mix *= .90 / max(1,.94*np.max(np.abs(mix)))
    sf.write(OUT/"Music"/(name+".ogg"),mix,RATE,subtype="VORBIS")


def render_menu_lyric():
    """A 6/8 melody in D major and B minor, with felt piano and bowed strings."""
    eighth = 60 / (52 * 3)
    bar_length = 6 * eighth
    chords = (
        (47, 54, 62, 66), (43, 50, 59, 62), (50, 57, 62, 66), (45, 52, 59, 64),
        (47, 54, 62, 69), (43, 50, 59, 66), (52, 59, 64, 67), (42, 54, 61, 64),
        (50, 57, 62, 66), (45, 52, 61, 64), (47, 54, 62, 66), (43, 50, 59, 62),
        (52, 59, 64, 67), (45, 52, 59, 64), (50, 57, 62, 66), (47, 54, 62, 66),
    )
    # Each melody phrase is written as (eighth-note offset, pitch, gentle accent).
    phrases = (
        ((0, 66, .80), (3.2, 69, .62), (4.9, 71, .53)),
        ((0, 74, .91), (3.25, 71, .68), (5, 69, .48)),
        ((0, 66, .74), (2.8, 69, .62), (4.25, 76, .68)),
        ((0, 73, .76), (3.55, 71, .54)),
        ((.1, 69, .66), (2.1, 66, .52), (3.65, 62, .58)),
        ((0, 67, .75), (3, 69, .59), (4.65, 71, .48)),
        ((0, 76, .84), (2.55, 74, .65), (4.2, 71, .51)),
        ((.06, 69, .66), (3.05, 66, .45)),
        ((0, 66, .78), (2.8, 69, .61), (4.4, 74, .70)),
        ((0, 76, .90), (3, 73, .66), (4.7, 71, .53)),
        ((0, 78, .87), (3, 76, .67), (4.55, 74, .51)),
        ((0, 71, .76), (3, 69, .50)),
        ((0, 67, .61), (2, 71, .56), (3.9, 76, .62)),
        ((0, 73, .75), (3.25, 69, .56)),
        ((0, 66, .69), (2.7, 64, .51), (4.1, 62, .50)),
        ((.2, 62, .57), (2.2, 59, .44)),
    )
    mix = np.zeros((round(len(chords) * bar_length * RATE), 2))

    def layer(note, start, gain, pan):
        index = (np.arange(note.size) + round(start * RATE)) % len(mix)
        mix[index, 0] += note * gain * np.sqrt((1 - pan) / 2)
        mix[index, 1] += note * gain * np.sqrt((1 + pan) / 2)

    def piano(midi, accent):
        t = samples(3.6)
        phase = TAU * 440 * 2**((midi - 69) / 12) * t
        fundamental = (np.sin(phase) + .17*np.sin(phase*1.0017)) * np.exp(-t*1.25)
        overtones = (.32*np.sin(2.002*phase)*np.exp(-t*2.8)
                     + .12*np.sin(3.014*phase)*np.exp(-t*4.5)
                     + .04*np.sin(4.04*phase)*np.exp(-t*8)) * accent
        return (fundamental + overtones)*taper(t,.019,.6)

    def string(midi, duration):
        t = samples(duration)
        phase = TAU * 440 * 2**((midi - 69) / 12) * t
        vibrato = .33*np.sin(TAU*4.2*t + midi)
        bow = np.sin(phase+vibrato) + .24*np.sin(2*phase+vibrato) + .08*np.sin(3*phase)
        swell = (.65+.35*np.sin(np.pi*t/t[-1])) * taper(t,.52,.82)
        return bow * swell

    for bar, chord in enumerate(chords):
        start = bar * bar_length
        layer(piano(chord[0],.42),start,.12,-.19)
        for offset,note in zip((1.4, 3.05, 4.65), chord[1:]):
            layer(piano(note,.40),start + offset*eighth,.065,-.27)
        for note,pan in ((chord[1],-.48),(chord[2],.58)):
            layer(string(note,bar_length+.45),start,.058,pan)
        for offset,note,accent in phrases[bar]:
            layer(piano(note,accent),start + offset*eighth,.27*accent,.12)

    dry = mix.copy()
    for delay, gain in ((.036,.16),(.069,.12),(.113,.09),(.179,.065),(.261,.05),(.38,.027)):
        mix += np.roll(dry[:,::-1],round(delay*RATE),axis=0)*gain
    sf.write(OUT/"Music"/"MenuLyric.ogg", np.tanh(mix*1.25), RATE, subtype="VORBIS")


def render_arrangement(name, duration, arrange):
    mix = np.zeros((round(duration * RATE), 2))

    def place(sound, start, gain, pan=0):
        index = (np.arange(sound.size) + round(start * RATE)) % len(mix)
        mix[index, 0] += sound * gain * np.sqrt((1 - pan) / 2)
        mix[index, 1] += sound * gain * np.sqrt((1 + pan) / 2)

    arrange(place)
    dry = mix.copy()
    for delay, gain in ((.057, .18), (.119, .12), (.21, .085), (.37, .05)):
        mix += np.roll(dry[:, ::-1], round(delay * RATE), axis=0) * gain
    sf.write(OUT/"Music"/(name+".ogg"), np.tanh(mix), RATE, subtype="VORBIS")


def render_doom_menu():
    beat = 60 / 52
    phrases = (
        ((38, 45), ((.48, 65), (2.3, 64))),
        ((34, 41), ((1.3, 62),)),
        ((36, 43), ((.65, 60), (2.1, 64))),
        ((33, 40), ((1.48, 61),)),
        ((38, 45), ((.55, 65), (2.4, 69))),
        ((31, 38), ((.8, 67), (2.35, 62))),
        ((34, 41), ((1.5, 65),)),
        ((33, 40), ((.65, 64), (2.5, 61))),
    )

    def arrange(place):
        for bar, (chord, notes) in enumerate(phrases):
            start = bar * 4 * beat
            place(voice(chord[0], 4.25 * beat, "cello"), start-.12, .15, -.25)
            place(voice(chord[1], 3.5 * beat, "cello"), start+.3, .067, .35)
            for offset, note in notes:
                place(voice(note, 2.8, "glass"), start+offset*beat, .145, -.10)
                place(voice(note-12, 2.5, "glass"), start+offset*beat+.12, .052, .27)

    render_arrangement("MenuAfterDoom", 32 * beat, arrange)


def render_castle_scores():
    rng = np.random.default_rng(1080)

    def march(place):
        beat = 60 / 90
        phrases = (
            (43, (55, 62, 65, 62)), (39, (63, 62, 58)),
            (46, (58, 65, 67, 65)), (38, (62, 57, 54)),
            (43, (55, 62, 67, 70)), (39, (67, 65, 63)),
            (48, (60, 67, 63, 60)), (38, (57, 54, 55)),
        )
        for bar, (bass, melody) in enumerate(phrases * 2):
            start = bar * 4 * beat
            place(voice(bass, 2.65, "cello"), start, .21, -.22)
            place(voice(bass+7, 2.50, "cello"), start+.09, .11, .36)
            for pos in (0, 1.5, 2, 3.5):
                place(drum(rng, pos == 0), start+pos*beat, .26 if pos == 0 else .12, -.16)
            for pos, note in zip((0, .75, 1.5, 2.5), melody):
                length = 1.19 if pos >= 1.5 else .52
                place(voice(note, length, "horn"), start+pos*beat, .37, .07)
                if bar >= 8:
                    place(voice(note-12, length, "horn"), start+pos*beat+.04, .13, .46)

    def tension(place):
        for bar, (bass, interval) in enumerate(((41, 1), (41, 6), (39, 1), (40, 6))*2):
            start = bar * 3
            place(voice(bass, 3.35, "cello"), start-.14, .23, -.18)
            place(voice(bass+12+interval, 3.35, "cello"), start+.06, .11, .43)
            for offset, gain in ((.25, .16), (.55, .10), (1.72, .13), (1.99, .08)):
                place(drum(rng, True), start+offset, gain)
            # Close, dissonant strings rise into the spaces between the low pulses.
            for note, pan in ((65+bar%4, -.48), (66+bar%4, .46)):
                bow = voice(note, 1.88, "cello")
                swell = np.linspace(0, 1, bow.size) ** 2
                place(bow * swell, start+.93, .19, pan)

    def depths(place):
        for bar, bass in enumerate((38, 38, 34, 39, 38, 36, 34, 37)):
            start = bar * 5
            place(voice(bass, 5.7, "cello"), start-.28, .25, -.27)
            place(voice(bass+13, 4.3, "flute"), start+.74, .079, .34)
            for offset, pitch, gain, pan in ((.25, 62, .19, -.45), (2.42, 63, .105, .48), (4.12, 57, .085, -.14)):
                place(voice(pitch-(bar%3), 1.9, "glass"), start+offset, gain, pan)
            place(drum(rng, True), start+.10, .115, .07)

    render_arrangement("Courtyard", 64 * 60 / 90, march)
    render_arrangement("ThroneTension", 24, tension)
    render_arrangement("DungeonDepths", 40, depths)


def render_final_battles():
    rng = np.random.default_rng(2170)
    duel_phrases = (
        ((43, 50, 58), (67, 70, 74, 72)), ((39, 46, 55), (70, 67, 65)),
        ((46, 53, 62), (65, 70, 74, 77)), ((38, 45, 54), (76, 74, 69)),
        ((43, 50, 58), (74, 77, 79, 82)), ((48, 55, 63), (79, 75, 72)),
        ((39, 46, 55), (67, 70, 75, 74)), ((38, 45, 54), (72, 69, 66)),
    )

    def duel(place, beat, storm):
        for bar, (chord, melody) in enumerate(duel_phrases * 2):
            at = bar * 4 * beat
            for i, step in enumerate((0, .5, 1.25, 1.75, 2.5, 3, 3.5)):
                note = chord[(0, 1, 0, 2, 1, 0, 1)[i]]
                place(voice(note, .55 * beat, "cello"), at+step*beat, .24 if i == 0 else .15, -.24)
            place(voice(chord[1], 4.16*beat, "cello"), at-.1, .11, .38)
            for i, note in enumerate(melody):
                pos = (0, .75, 1.5, 2.45)[i]
                duration = (1.45 if i == len(melody)-1 else .76)*beat
                place(voice(note, duration, "horn"), at+pos*beat, .30, -.05)
                if storm:
                    place(voice(note-12, duration, "horn"), at+pos*beat+.03, .17, .36)
                elif bar >= 8:
                    place(voice(note+7, duration, "flute"), at+pos*beat+.08, .083, .34)
            pattern = (0, 1, 1.75, 2.5, 3.5) if storm else (0, 1.75, 3)
            for i, pos in enumerate(pattern):
                heavy = i == 0 or (storm and i == 3)
                place(drum(rng, heavy), at+pos*beat, .33 if heavy else .16, .10)

    def choir(midi, duration):
        t = samples(duration)
        freq = 440 * 2 ** ((midi - 69) / 12)
        phase = TAU * freq * t + .29 * np.sin(TAU * 4.8 * t + midi)
        vowels = ((360, 160, .48), (850, 230, .24), (1250, 320, .18))
        signal = np.sin(phase)*.44
        for harmonic in range(2, 10):
            weight = sum(gain*np.exp(-((harmonic*freq-center)/width)**2)
                         for center, width, gain in vowels)
            signal += weight*np.sin(harmonic*phase + harmonic*.7)
        return signal * taper(t, .37, .48)

    dragon_bpm = 90

    def dragon(place):
        eighth = 60 / (dragon_bpm * 3)
        phrases = (
            ((38, 45, 53), (62, 65, 69, 70)), ((34, 41, 50), (68, 65, 62)),
            ((39, 46, 55), (63, 67, 70, 74)), ((37, 44, 53), (73, 70, 65)),
            ((38, 45, 53), (69, 74, 77, 81)), ((34, 41, 50), (82, 77, 74)),
            ((43, 50, 58), (70, 74, 79, 77)), ((37, 44, 53), (76, 70, 73)),
        )
        for bar, (chord, melody) in enumerate(phrases * 3):
            at = bar * 6 * eighth
            place(voice(chord[0], 7.4*eighth, "cello"), at-.12, .25, -.19)
            for pitch, pan in zip(chord[1:], (-.49, .49)):
                place(choir(pitch+12, 7.3*eighth), at-.09, .19, pan)
            for offset, note in zip((0, 1.8, 3, 4.25), melody):
                place(voice(note, (2.4 if offset >= 3 else 1.85)*eighth, "horn"),
                      at+offset*eighth, .23 if bar < 8 else .33, .04)
            for offset in ((0, 3) if bar < 8 else (0, 2, 3, 5)):
                heavy = offset in (0, 3)
                place(drum(rng, heavy), at+offset*eighth, .36 if heavy else .16, -.07)
            if bar >= 8:
                for i, offset in enumerate((.5, 1.5, 2.5, 3.5, 4.5, 5.5)):
                    place(voice(chord[i%3]+12, 1.4*eighth, "cello"), at+offset*eighth, .125, .31)

    for name, bpm, storm in (("Redcliff", 112, False), ("RedcliffStorm", 128, True)):
        beat = 60 / bpm
        render_arrangement(name, 64*beat, lambda place: duel(place, beat, storm))
    render_arrangement("Dragon", 48*60/dragon_bpm, dragon)


def render_floor_crack():
    rng = np.random.default_rng(181)
    t = samples(.85)
    dust = band_noise(t, rng, 330, 6200)
    low = band_noise(t, rng, 54, 470)
    sound = np.zeros(t.shape)
    for at, gain in ((.035, .33), (.17, .27), (.31, .49), (.46, .55), (.58, .68), (.70, .95)):
        dt = np.maximum(t-at, 0)
        impact = dust*np.exp(-105*dt) + .68*low*np.exp(-26*dt)
        impact += .42*np.sin(TAU*(112*dt-120*dt**2))*np.exp(-34*dt)
        sound += gain*impact*np.clip(dt/.003, 0, 1)
    sound += .28*low*np.clip((t-.21)/.50, 0, 1)
    sound *= taper(t, .012, .046)
    sound *= .83 / np.max(np.abs(sound))
    sf.write(OUT/"Effects"/"FloorCrack.wav", sound, RATE, subtype="PCM_16")


def render_throne_fall():
    rng = np.random.default_rng(613)
    t = samples(1.65)
    progress = t / t[-1]
    air = band_noise(t, rng, 115, 2100)
    rumble = band_noise(t, rng, 48, 340)
    fall = air * (.11 + .42 * progress**2) + .19 * rumble * progress
    rubble = band_noise(t, rng, 360, 4300)
    for at, gain in ((.05, .28), (.19, .18), (.37, .23), (.66, .16), (1.03, .20), (1.38, .15)):
        dt = np.maximum(t-at, 0)
        fall += gain * rubble * np.exp(-45*dt) * np.clip(dt/.004, 0, 1)
    fall *= taper(t, .026, .053)
    fall *= .73 / np.max(np.abs(fall))
    sf.write(OUT/"Effects"/"ThroneFall.wav", fall, RATE, subtype="PCM_16")

    t = samples(.90)
    rock = band_noise(t, rng, 95, 1950)
    thud = np.sin(TAU*(51*t + 48*(1-np.exp(-t*19))/19))
    landing = .85 * thud * np.exp(-t*13) + .28 * rock * np.exp(-t*22)
    for at, gain in ((.087, .22), (.17, .17), (.27, .11), (.45, .082)):
        dt = np.maximum(t-at, 0)
        landing += gain * rock * np.exp(-34*dt) * np.clip(dt/.005, 0, 1)
    landing *= taper(t, .005, .06)
    landing *= .84 / np.max(np.abs(landing))
    sf.write(OUT/"Effects"/"ThroneLanding.wav", landing, RATE, subtype="PCM_16")


def foley():
    rng = np.random.default_rng(951)
    def write(name, seconds, build):
        t = samples(seconds)
        sound = build(t)
        sound *= taper(t,.003,.045)
        sound *= .85/max(.001,np.max(np.abs(sound)))
        sf.write(OUT/"Effects"/(name+".wav"),sound,RATE,subtype="PCM_16")

    def bell(t):
        modes = ((.50,.46,1.65),(1,.79,1.45),(1.19,.55,1.8),
                 (1.50,.32,2.9),(2.02,.38,3.3),(2.49,.27,5.2),(3.08,.15,8))
        return sum(gain*np.sin(TAU*320*ratio*t)*np.exp(-t*decay)
                   for ratio,gain,decay in modes) + .13*band_noise(t,rng,1200,6800)*np.exp(-t*95)

    def knocks(t, centers, band, decay):
        n = band_noise(t,rng,*band)
        return sum(n*np.exp(-np.abs(t-center)*decay)/(1+i*.48) for i,center in enumerate(centers))

    write("Bell",3.2,bell)
    write("Paper",.47,lambda t:knocks(t,(.06,.14,.31),(480,4500),37))
    write("Cloth",.32,lambda t:knocks(t,(.07,.18),(230,2300),31))
    write("Chest",.82,lambda t:knocks(t,(.04,.23,.54),(125,1900),31)*.49+np.sin(TAU*134*t)*np.exp(-np.abs(t-.54)*42)*.38)
    write("Stone",.76,lambda t:knocks(t,(.075,.20,.39),(95,1250),16)*.43+np.sin(TAU*79*t)*np.exp(-np.abs(t-.39)*27)*.4)
    write("Metal",.65,lambda t:knocks(t,(.04,.17,.31),(420,3500),31)*.35+np.sin(TAU*441*t)*np.exp(-t*7)*.27)
    write("Gate",1.26,lambda t:knocks(t,(.07,.21,.35,.48,.68,.90,1.11),(125,2550),16)*.39+np.sin(TAU*55*t)*np.exp(-np.abs(t-1.11)*30)*.48)
    write("Key",.63,lambda t:sum(np.sin(TAU*h*t)*np.exp(-np.abs(t-c)*d) for h,c,d in ((1150,.05,29),(1562,.16,29),(2080,.29,36))))
    write("Water",.73,lambda t:band_noise(t,rng,90,2400)*(.22+.15*np.sin(t*87))*np.sin(np.pi*t/t[-1])**2+ .08*np.sin(TAU*(280*t-165*t*t))*np.exp(-t*5))
    write("Rune",1.05,lambda t:sum(np.sin(TAU*f*t)*np.sin(np.pi*np.clip((t-c)/.85,0,1))**2 for f,c in ((246.94,0),(369.99,.07),(523.25,.15))))


    def resonance(t, impact, modes, decay):
        dt = np.maximum(0, t-impact)
        ring = sum(gain*np.sin(TAU*freq*dt)*np.exp(-dt*decay*ratio)
                   for freq,gain,ratio in modes)
        return ring * (t>=impact)

    def scrape(t, start, duration, band, rate):
        phase = np.clip((t-start)/duration,0,1)
        envelope = np.sin(np.pi*phase)**1.8
        rasp = .55+.45*np.sin(TAU*rate*t)**2
        return band_noise(t,rng,*band)*envelope*rasp

    def wood(t, at):
        return resonance(t,at,((86,.60,1),(143,.38,1.35),(225,.2,1.9)),19)

    def iron(t, at):
        return resonance(t,at,((530,.42,.7),(831,.32,1),(1439,.22,1.4)),29)

    def glass(t, at):
        return resonance(t,at,((1338,.9,.7),(2317,.42,1),(3103,.3,1.7)),16)

    def potion(t):
        cork = .39*resonance(t,.06,((186,.78,1),(375,.36,1.7),(743,.22,2.7)),50)
        cork += .12*knocks(t,(.059,),(340,4600),66)
        vial = .18*glass(t,.083)
        sip = .20*scrape(t,.16,.30,(155,1500),15)
        for impact, pitch in ((.22,228),(.36,184)):
            dt = np.maximum(0,t-impact)
            gulp = np.sin(TAU*(pitch*dt+117*(1-np.exp(-dt*27))/27))
            sip += .24*gulp*(1-np.exp(-dt*85))*np.exp(-dt*22)
        shimmer = .23*resonance(t,.49,((523.25,1,1),(1051,.19,2),(1602,.12,2.9)),5.3)
        shimmer += .17*resonance(t,.62,((783.99,1,1),(1578,.14,2.3)),5.8)
        shimmer += .085*resonance(t,.74,((1046.50,1,1),(2099,.12,2.4)),7.2)
        return cork+vial+sip+shimmer

    write("Potion",1.35,potion)
    write("SwampBell",3.6,lambda t:resonance(t,.012,((104,.57,.63),(207,1,1),
          (249,.48,1.25),(412,.44,2.25),(598,.15,3.8),(910,.1,5.2)),1.45)
          +.12*knocks(t,(.015,),(390,1900),55))
    write("Toy",.29,lambda t:wood(t,.037)+.40*wood(t,.134))
    write("Bucket",.64,lambda t:iron(t,.04)+.27*iron(t,.23)+.33*scrape(t,.08,.44,(350,1800),7))
    write("Crate",.73,lambda t:.62*wood(t,.04)+.8*wood(t,.42)+.26*scrape(t,.17,.26,(170,1150),33))
    write("Satchel",.56,lambda t:.47*scrape(t,.02,.36,(280,2600),13)+.20*wood(t,.37)
          +.16*scrape(t,.34,.15,(1000,4300),45))
    write("Herbs",.40,lambda t:.44*scrape(t,.04,.18,(1600,6900),42)
          +.25*knocks(t,(.068,.114,.23),(2000,7300),75))
    write("Vial",.48,lambda t:glass(t,.036)+.3*glass(t,.148)
          +.16*knocks(t,(.08,.18),(350,2700),35))
    write("Tablet",.55,lambda t:.62*scrape(t,.06,.39,(680,3200),4)
          +.10*resonance(t,.036,((291,.75,1),(549,.25,2)),29))
    write("Seal",.91,lambda t:.75*scrape(t,.08,.57,(110,1950),9)
          +.31*knocks(t,(.28,.52,.70),(190,2350),48)+.39*wood(t,.72))
    write("WeightLift",.63,lambda t:.74*scrape(t,.04,.42,(100,1200),11)
          +.27*knocks(t,(.25,.40),(800,2500),26))
    write("WeightSet",.68,lambda t:.76*resonance(t,.09,((56,1,.8),(120,.4,1.3),
          (214,.24,1.8)),14)+.30*knocks(t,(.09,.25,.34),(120,1650),36))
    write("Lever",.57,lambda t:.47*iron(t,.032)+.33*scrape(t,.09,.23,(360,2450),17)+.85*iron(t,.34))
    write("Valve",.95,lambda t:.38*iron(t,.04)+.35*scrape(t,.07,.48,(510,3700),12)
          +.48*scrape(t,.34,.54,(280,2100),44))
    write("WoodDoor",1.03,lambda t:.37*iron(t,.03)+.29*scrape(t,.09,.59,(180,1450),17)
          +.24*np.sin(TAU*(185*t+83*t*t))*np.sin(np.pi*np.clip((t-.11)/.57,0,1))**2+.6*wood(t,.73))
    write("Winch",1.60,lambda t:sum(.44*iron(t,at) for at in (.06,.16,.28,.43,.59,.77,1.04))
          +.37*scrape(t,.11,1.19,(140,1680),18)+.5*wood(t,1.37))
    write("BridgeSettle",1.34,lambda t:.53*scrape(t,.07,.85,(90,990),12)
          +.60*wood(t,.74)+.85*wood(t,1.05))
    write("GateClose",.86,lambda t:.33*scrape(t,.03,.57,(210,2540),23)
          +.34*iron(t,.45)+.49*iron(t,.60)+.71*resonance(t,.60,((65,1,.8),(128,.42,1.3)),14))


if __name__ == "__main__":
    for folder in ("Music","Effects"):
        (OUT/folder).mkdir(parents=True,exist_ok=True)
    for track, score in SCORES.items():
        render_score(track,score)
    render_castle_scores()
    render_final_battles()
    render_menu_lyric()
    render_doom_menu()
    foley()
    render_floor_crack()
    render_throne_fall()
