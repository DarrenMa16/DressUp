VAR splain_catalogue = false

->Start


=== Start ===

#speaker Narrator
I dial the number for Splain.

#speaker Federico
Federico speaking.

#speaker Blair
Hi! This is Blair calling on Estelle's behalf.

#speaker Federico
Ah, is this about a sponsorship?

#speaker Blair
Yes!

#speaker Federico
Well, we do have the space.

#speaker Federico
But are you sure you want to partner with us?

+ [Yes] ->YesPartner
+ [Nevermind] ->NoPartner

=== NoPartner ===
#speaker Blair
Ah... um...

#speaker Blair
Nevermind!

#speaker Blair
I apologize.

#speaker Narrator
I end the call quickly due to embarrassment.

->END

=== YesPartner ===

~ splain_catalogue = true

#speaker Blair
Yes, of course!

#speaker Federico
If you say so!

#speaker Federico
Then my team shall arrange it logistics later today.

#speaker Blair
Thank you so much!

#speaker Federico
My pleasure.

#speaker Blair
I end the call smiling.

->END

