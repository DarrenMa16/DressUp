
VAR seduisant_catalogue = false

->Start


=== Start ===
#speaker Narrator
I pick up the phone and dial the number for Séduisant.

#speaker Narrator
Someone picks up on the third ring.

#speaker Sébastion
Hello?

#speaker Blair
Hi! This is Blair, Estelle's stylist.

#speaker Blair
I'm calling to—

#speaker Sébastion
Request our latest collection?

#speaker Blair
Ah... yes. Request your latest collection.

#speaker Sébastion
Right, well, if this is for the upcoming fashion week, we're already quite booked.

+[Push for a collaboration] ->PushForward
+[Hang up] ->HangUp

=== PushForward ===
#speaker Blair
Is there nothing you can do?

#speaker Sébastion
I can take a look.

#speaker Narrator
I hear some brief rustling.

#speaker Sébastion
I'm sorry, darling.

#speaker Sébastion
Well, we have one more sponsorship spot left.

#speaker Sébastion
But another party has already expressed interest.

#speaker Narrator
What do I say?

+[Estelle can improve brand image] ->PitchEstelle
+[Compliment the collection] ->ComplimentCollection

=== HangUp ===

#speaker Blair
Ah, I see.

#speaker Blair
Thanks for your time.

#speaker Sébastion
Sure.

#speaker Narrator
Then the phone clicks, ending the call.

->END

=== PitchEstelle ===
#speaker Blair
I'm not sure if you're aware, but Estelle is a rising star, and she would really lift up Séduisant's image.

#speaker Sébastion
Hah!

#speaker Sébastion
Darling, we've been around for over a century.

#speaker Sébastion
Are you sure it's not the other way around?

+[Compliment Collection] ->ComplimentCollection
+[Double down] ->DoubleDown

=== DoubleDown ===
#speaker Blair
Of course.

#speaker Blair
I just meant that Estelle would help to further establish your brand among the youth, given her popularity.

#speaker Sébastion
That's very thoughtful of you, Blair.

#speaker Sébastion
However, I must decline.

#speaker Sébastion
We have enough celebrities we're dressing for the upcoming event.

#speaker Sébastion
Thank you for your interest.

#speaker Narrator
The phone clicks, and the call ends.

->END

=== ComplimentCollection ===
#speaker Blair
Well, I just really love your newest collection.

#speaker Blair
And I think the concept suits Estelle well.

#speaker Sébastion
Is that so?

+ [Mention Séduisant's cutesy vibe] ->CutesyVibe
+ [Mention Séduiant's collaboration peices] ->CollabPiece

=== CutesyVibe ===
#speaker Blair
Yes!

#speaker Blair
Estelle's features naturally compliment Séduisant's cutesy vibe.

#speaker Sébastion
I see...

#speaker Narrator
The phone goes silent for a brief second.

#speaker Sébastion
Unfortunately, there's just nothing I can do about the situation.

#speaker Sébastion
Perhaps next time.

#speaker Sébastion
Thanks for your call.

#speaker Narrator
Then the phone clicks, and the call ends.

->END

=== CollabPiece ===
#speaker Blair
Séduisant's newest piece and collaboration with Moo Moo would be perfect for Estelle!

#speaker Blair
She really suits that cute and sultry vibe.

#speaker Narrator
There's a pause on the other end.

#speaker Sébastion
That is true.

#speaker Sébastion
She does, indeed, have the face for it.

#speaker Sébastion
Tell you what, why don't I take another look and see if I can pull some strings?

~ seduisant_catalogue = true

#speaker Sébastion
We'd love to have Estelle partner with us for this upcoming event.

#speaker Blair
Yes! Thank you so much.

#speaker Sébastion
Well then, we'll be in touch.

#speaker Narrator
Then the call ends with a soft click.

->END