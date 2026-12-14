VAR vespera_catalogue = false

->Start

=== Start ===
#speaker Narrator
I pick up the phone and dial the number for Vespera.

#speaker Narrator
The phone rings for a long time, but no one picks up.

+ [Call Again] ->CallAgain
+ [Give Up] ->GiveUp

=== CallAgain ===
#speaker Narrator
I don't let it get to me.

#speaker Narrator
Perhaps they are simply busy.

#speaker Narrator
After a few minutes, I call again.

#speaker Narrator
. . .

#speaker Narrator
Nothing.

+ [Call Again] ->CallAgain2
+ [Give Up] ->GiveUp

=== GiveUp ===
#speaker Narrator
I decided to give up and call another house...
->END

=== CallAgain2 ===
#speaker Narrator
I decide to call one more time.

#speaker Narrator
Any more than that, and I might be imposing.

#speaker Narrator
Finally, on the last ring, someone picks up.

#speaker Dorian
I heard you call the first time.

#speaker Dorian
Do you, perhaps, not know how to read social cues?

#speaker Blair
I'm so sorry. Is now a bad time?

#speaker Dorian
Is it ever a good time?

#speaker Narrator
I pause for a moment before answering.

#speaker Blair
I'm Blair, Estelle's stylist. I'm just calling to ask about—

#speaker Dorian
No.

#speaker Blair
For Estelle—

#speaker Dorian
You want to use our collection for Estelle Fanning, and the answer is no!

+ [Apologize and hang up] ->Apologize
+ [Push forward] ->PushForward2

=== Apologize ===
#speaker Blair
I'm sorry for bothering you then.

#speaker Narrator
The call abruptly ends, leaving me speechless.

->END

=== PushForward2 ===
#speaker Blair
May I ask why?

#speaker Dorian
I should be asking you that question.

#speaker Dorian
Why do you specifically want to partner with Vespera?

+ [I was inspired by your brand's story] ->BrandStory
+ [I want a more glamourous look] ->GlamourousLook
+ [I wanted something more sexy and romantic] ->RomanticGoth

=== BrandStory ===
#speaker Blair
I was inspired by your brand's story; it's so tragically romantic.

#speaker Dorian
Sure, kid,

#speaker Narrator
Another long pause.

#speaker Dorian
For Estelle, was it?

#speaker Dorian
Just have Eliza contact me.

#speaker Dorian
I'll have something arranged.

~ vespera_catalogue = true

#speaker Blair
Thank y—

#speaker Dorian
Now, goodbye.

#speaker Narrator
The call ends, leaving me baffled.

#speaker Narrator
I promptly notify Eliza of the situation, who gives me a sad smile.

#speaker Eliza
He's usually a nicer guy.

#speaker Narrator
I can only hope Eliza is right.

->END

=== RomanticGoth ===
#speaker Blair
I believe Estelle would look great in a more sexy and romantic look.

#speaker Blair
Which you are pretty good at.

#speaker Narrator
Dorian gives me a long sigh.

#speaker Dorian
Call Séduisant.

#speaker Dorian
They need the publicity more than I do.

#speaker Narrator
Then the call abruptly ends before I can object.

->END

=== GlamourousLook ===
#speaker Blair
I wanted to give Estelle a more glamourous look.

#speaker Narrator
This is a long pause, followed by the sound of grinding teeth.

#speaker Dorian
Then you sure have the wrong fucking house!

#speaker Narrator
The call ends before I can say anything else.

->END