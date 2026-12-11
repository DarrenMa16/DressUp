
VAR bellarie_catalogue = false

->Start

=== Start ===
#speaker Narrator
I dial the number for Bellaire.

#speaker Daniel
Hello, this is Daniel.

#speaker Blair
Hi Daniel, I'm calling to ask about a sponsorship.

#speaker Daniel
Ah, yes...

#speaker Daniel
For Estelle, was it?

#speaker Blair
Yes! We would love to try own some of your gowns.

#speaker Daniel
Oh  dear, but we've already entered another contract!

+[Is it binding?] ->IsItBinding
+[Thanks for your time] ->ThankForTime

=== ThankForTime ===
#speaker Blair
Oh! Well, thank you for your time then.

#speaker Daniel
Of course.

#speaker Narrator
Then he hangs up and all I can hear are long beeps from the phone.
->END

=== IsItBinding ===
#speaker Blair
Is the contract binding?

#speaker Narrator
Daniel let out a laugh.

#speaker Daniel
Clever.

#speaker Daniel
Then how well does Estelle fit our concept?

+[Estelle's features allow for natural glam.] ->NaturalGlam
+[Estelle's image is clean and cutesy.] ->CleanCutesy

=== NaturalGlam ===

~ bellarie_catalogue = true

#speaker Blair
Well, Estelle's face is naturally suited for glam.

#speaker Daniel
That is a good point.

#speaker Daniel
Wonderful, then I shall have my team reach out.

#speaker Daniel
Talk soon, Blair.

#speaker Narrator
The call ends, leaving me feeling infinitely lighter.

->END

=== CleanCutesy ===
#speaker Blair
Estelle's public image is clean and cutesy, isn't that perfect?

#speaker Daniel
But I'm afraid that's not what we're looking for.

#speaker Blair
Oh... My apologies.

#speaker Daniel
Well then, if that's all, have a good day, Blair.

#speaker Narrator
The call ends.

->END
