
VAR vespera_catalogue = false

->Start


=== Start ===
#speaker Narrator
I dial the number for Vespera.

#speaker Dorian
What.

#speaker Blair
I'm so sorry for bothering you, but I was wondering if Vespera would sponsor Estelle?

#speaker Dorian
And why would I do that?

+[Chill, old man] ->Chill
+[What do you have to lose?] ->WhatToLose

=== Chill ===
#speaker Blair
Chill, old man.

#speaker Narrator
Dorian abruptly hangs up on me.

->END

=== WhatToLose ===
#speaker Blair
Vespera has nothing to lose by sponsoring Estelle.

#speaker Blair
She's beautiful and a popular actress.

#speaker Narrator
I hear a long sigh come through the phone.

#speaker Dorian
And why us? What piece do you even like?

+[Mermaid Gown] ->MermaidGown
+[Leather Jacket] ->LeatherJacket

=== LeatherJacket ===
#speaker Blair
The leather jacket!

#speaker Narrator
A pause.

#speaker Dorian
Did you even do your research?!

#speaker Narrator
Dorian hangs up, leaving me dumbfounded.

->END

=== MermaidGown ===
~ vespera_catalogue = true
#speaker Blair
The mermaid gown is beautiful...

#speaker Dorian
Well, at least you have taste.

#speaker Dorian
You know what?

#speaker Dorian
Just have Eliza contact me.

#speaker Blair
Does that mean we have a deal...?

#speaker Dorian
That depends on Eliza, doesn't it?

#speaker Narrator
Dorian hangs up on me.

#speaker Narrator
As soon as he does, I head for Eliza's office.

#speaker Eliza
It's Dorian, isn't it?

#speaker Eliza
Just leave it to me. Consider the sponsorship secured.

->END

