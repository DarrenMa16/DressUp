VAR moomoo_catalogue = false

->Start

=== Start ===
#speaker Narrator
I dial the number for Moo Moo.

#speaker Momo
Hellooooo! Momo here.

#speaker Blair
Hi Momo! Just wondering—

#speaker Momo
I know, I know.

#speaker Momo
Quiz first , okay? I keep it easy.

#speaker Momo
Just one question: what is Moo Moo's latest collection inspired by?

+[Lolita fashion] ->Lolita
+[Grunge fashion] ->Grunge

=== Grunge ===
#speaker Blair
Grunge fashion!

#speaker Momo
NOPE!

#speaker Momo
That's so not cute, Blair.

#speaker Momo
Goodbye.

#speaker Narrator
The call ends.

->END

=== Lolita ===

~ moomoo_catalogue = true

#speaker Blair
The Lolita style!

#speaker Momo
Ding, ding, ding!

#speaker Momo
We have a winner!

#speaker Momo
Now, you were calling about a sponsorship?"

#speaker Blair
Right, so then—

#speaker Momo
Just consider it done, hm?

#speaker Momo
I'll be in touch.

#speaker Momo
Toodeloo!

#speaker Narrator
The call ends.

#speaker Narrator
Well, that was easy... Right?

->END




