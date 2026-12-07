
VAR bellaire_catalogue = false

->Start

=== Start ===
#speaker Narrator
I pick up the phone and dial the number for Bellaire.

#speaker Narrator
Luckily, they pick up on the first ring.

#speaker Daniel
Hello, this is Daniel.

#speaker Daniel
Who am I speaking to?

#speaker Blair
Hi! This is Blair, Estelle's stylist?

#speaker Daniel
Nice to meet you, Blair.

#speaker Daniel
Are you calling about the upcoming event?

#speaker Blair
Yes. I was wondering if you would like to sponsor Estelle...

#speaker Daniel
I'd love to. She's a lovely young lady.

#speaker Daniel
But our collection is highly coveted.

#speaker Daniel
Why should we sponsor Estelle over someone else?

+[Estelle fits the glamourous look] ->FitsGlamour
+[Estelle fits the cutesy look] ->FitsCute


=== FitsGlamour ===
#speaker Blair
Estelle's image may be more soft, but her features fit the glamourous look.

#speaker Blair
She has the visual charisma.

#speaker Blair
Don't you agree?

#speaker Narrator
Daniel goes quiet, seemingly thinking about what I just said.

#speaker Daniel
I suppose you are right.

#speaker Daniel
Her eyes a quite striking.

#speaker Blair
Right?

#speaker Narrator
Daniel lets out a laugh.

#speaker Daniel
Alright, well then, I'll send you the details.

~ bellaire_catalogue = true

#speaker Narrator
You breathe a sigh of relief, given that Daniel seems to be easygoing.

#speaker Blair
I look forward to hearing from you!

#speaker Daniel
Yes, well, talk soon, Blair.

#speaker Narrator
The call ends, leaving my shoulders feeling lighter.

->END

=== FitsCute ===
#speaker Blair
Estelle fits the cutesy look perfectly.

#speaker Blair
That pairs well with your brand's image, doesn't it?

#speaker Daniel
While I appreciate the thought, I'm afraid that's not quite the direction we were thinking of.

#speaker Daniel
That being said, perhaps we can attempt a partnership at another time.

#speaker Blair
Ah...

#speaker Daniel
It was a lovely talk.

#speaker Narrator
I nod, though he can not see me. 

#speaker Narrator
Then the call ends, leaving me defeated.

->END
