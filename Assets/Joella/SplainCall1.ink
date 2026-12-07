
VAR splain_catalogue = false

->Start

=== Start ===
#speaker Narrator
I pick up the phone and dial the number for Splain.

#speaker Narrator
Someone picks up on the fourth ring.

#speaker Federico
Hello? You've reached Federico.

#speaker Blair
Hi! This is Blair, Estelle's stylist.

#speaker Federico
Ah, Blair!

#speaker Federico
Wonderful to hear from you.

#speaker Federico
Is Estelle in need of some clothes for the upcoming show?

#speaker Blair
Yes, and I was wondering if you would like to sponor us.

#speaker Federico
We would love to, but it's hard to say right now.

+[Ask why] ->AskWhy
+[Thank Federico and hang up] ->ThankFederico

=== AskWhy ===
#speaker Blair
May I ask why?

#speaker Federico
I'm just not sure if we're the best suited for Estelle in this situation.

#speaker Federico
Wouldn't you say?

+ [Agree] ->ThankFederico
+ [Pitch the concept of office siren] ->OfficeSiren
+ [Pitch the concept of romantic goth] ->Goth

=== ThankFederico ===
#speaker Blair
I understand.

#speaker Blair
Well, thank you for your time anyways.

#speaker Federico
But of course.

#speaker Narrator
Then the call ends, and I'm left feeling a bit more hopeless than before.

->END

=== OfficeSiren ===
#speaker Blair
Although Estelle has a more delicate image, her features are quite striking.

#speaker Blair
So I was actually considering the office siren aesthetic for the upcoming fashion week.

#speaker Federico
Office siren?

#speaker Federico
Hmm...

#speaker Federico
I like it.

#speaker Federico
Estelle would be able to pull that off, wouldn't it?

#speaker narrator
Federico let out a deep, jolly laugh.

#speaker Federico
I'll have someone send the catalogue tomorrow morning.

#speaker Federico
Just keep an eye out.

#speaker Federico
I'm sure Eliza can handle the rest.

~ splain_catalogue = true

#speaker Blair
Thank you so much!

#speaker Narrator
I end the call smiling. 

#speaker Narrator
This will be great.

->END

=== Goth ===
#speaker Blair
I think Estelle has striking features, and I'm considering a romantic goth aesthetic for her.

#speaker Federico
Oh, wow.

#speaker Federico
All the more reason to contact another house then, isn't it?

#speaker Narrator
Federico let out a low chuckle. 

#speaker Federico
I wish you the best of luck, Blair.

#speaker Narrator
Then, before I can say anything more, the call ends.

->END