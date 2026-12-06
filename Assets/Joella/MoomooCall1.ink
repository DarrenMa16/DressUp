
VAR moomoo_catalogue = false

->Start

=== Start ===
#speaker Narrator
I pick up the phone and dial the number for Moo Moo.

#speaker Narrator
Someone picks up on the second ring.

#speaker Momo
Hello! Momo speaking.

#speaker Blair
Hi! This is Blair, Estelle's stylist.

#speaker Momo
Oh, yes! Hi!

#speaker Blair
I'm calling to ask about a possible partnership for the upcoming Newk York Fashion Week.

#speaker Momo
Ah, that.

#speaker Momo
Sure, sure.

#speaker Momo
As long as you can pass our partnership quiz.

#speaker Blair
Quiz?

#speaker Momo
Yes, yes.

#speaker Momo
Just 2 questions, yes? No wrong answers.

#speaker Momo
Easy-peasy.

#speaker Momo
What year were we founded?

+[1913] ->c1913
+[1914] ->c1914
+[1927] ->c1927
+[192]8 ->c1928

=== c1913 ===
#speaker Blair
Um... 1913?

#speaker Momo
Whoop whoop!

#speaker Momo
That is correct.

#speaker Momo
Nice.

#speaker Momo
But to be honest, it was a really easy question, wans't it?

#speaker Narrator
Momo let out a loud cackle.

#speaker Narrator
I have to wonder if all fashion designers are like this.

#speaker Momo
Now, for our next question!

#speaker Momo
Which house did we recently collaborate with?

+[Séduisant] ->Seduisant
+[Bellaire] ->Bellaire
+[Vespera] ->Vespera
+[Splain] ->Splain

=== c1914 ===
#speaker Blair
Um... 1914?

#speaker Momo
EEEH!

#speaker Momo
WRONG!

#speaker Momo
Whomp Whomp.

#speaker Momo
Better luck next time!

#speaker Narrator
Then the call ends, leaving me baffled about the whole exchange.
->END

=== c1927 ===
#speaker Blair
Um... 1927?

#speaker Momo
EEEH!

#speaker Momo
WRONG!

#speaker Momo
That's the wrong decade.

#speaker Momo
Whomp Whomp.

#speaker Momo
Better luck next time!

#speaker Narrator
Then the call ends, leaving me baffled about the whole exchange.
->END

=== c1928 ===
#speaker Blair
Um... 1928?

#speaker Momo
EEEH!

#speaker Momo
WRONG!

#speaker Momo
Wow that is far off.

#speaker Momo
Whomp Whomp.

#speaker Momo
Better luck next time!

#speaker Narrator
Then the call ends, leaving me baffled about the whole exchange.
->END

=== Splain ===
#speaker Blaire
It's Splain, isn't it?

#speaker Momo
Erm... No.

#speaker Momo
That's wrong.

#speaker Momo
Did you even do any research?

#speaker Momo
Urmmmmmmm.

#spealer Momo
Well, it was nice talking to you!

#speaker Momo
Better luck next time.

#speaker Narrator
Then the call ends, leaving me baffled.
->END

=== Bellaire ===
#speaker Blaire
It's Bellaire, isn't it?

#speaker Momo
Erm... No.

#speaker Momo
Our aesthetics are so different. How could yo u get it confused?

#speaker Momo
Did you even do any research?

#speaker Momo
Urmmmmmmm.

#spealer Momo
Well, it was nice talking to you!

#speaker Momo
Better luck next time.

#speaker Narrator
Then the call ends, leaving me baffled.
->END

=== Vespera ===
#speaker Blaire
It's Vespera, isn't it?

#speaker Momo
Hahahaha... no.

#speaker Momo
That's wrong.

#speaker Momo
Did you even do any research?

#speaker Momo
Urmmmmmmm.

#spealer Momo
Well, it was nice talking to you!

#speaker Momo
Better luck next time.

#speaker Narrator
Then the call ends, leaving me baffled.
-> END

=== Seduisant ===
#speaker Blaire
It's Séduisant, isn't it?

#speaker Momo
Why, yes!

#speaker Momo
Looks like someone was paying attention.

~moomoo_catalogue = true

#speaker Narrator
Momo lets out a giggle.

#speaker Momo
It's always important for us to play these little games.

#speaker Momo
We're so popular, everyone wants to partner with us, you know?

#speaker Momo
But not everyone is deserving of that spot.

#speaker Momo
You know?

#speaker Blair
Right. Of course. I understand.

#speaker Momo
Great! Will then, just keep an eye out.

#speaker Momo
We'll send our collection your way some time.

#speaker Momo
Excited to see how you style Estelle!

#speaker Narrator
And with that, a click sound rings out in my ear, effectively ending the call.

->END