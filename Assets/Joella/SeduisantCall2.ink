
VAR seduisant_catalogue = false

->Start

=== Start ===

#speaker Narrator
I dial the number for Séduisant.

#speaker Sébastion
Hello?

#speaker Blair
Hi Sébastion! It's Blair calling.

#speaker Sébastion
Oh, Estelle's new stylist?

#speaker Blair
Yes, I'm calling to ask about a possible sponsorship.

#speaker Sébastion
Is that so?

#speaker Blair
Yes! We'd love to collab because...

+[Séduisant is best known for its sexy aesthetic] ->Sexy
+[Séduisant is best known for its simple aesthetic] ->Simple

=== Simple ===
#speaker Blair
Séduisant is best known for its simple aesthetic!

#speaker Sébastion
Hm?

#speaker Sébastion
Well, if simple is what you prefer, best to try Splain, wouldn't it?

#speaker Blair
Ah, no. I meant—

#speaker Sébastion
Have a nice day, Blair.

#speaker Narrator
Sébastion then hangs up the phone.

->END

=== Sexy ===
#speaker Blair
Séduisant is best known for its simple aesthetic!

#speaker Blair
Which is perfect for us.

#speaker Sébastion
That is true...

#speaker Sébastion
Any particular piece you were eyeing?

+ [The leather jacket] ->LeatherJacket
+ [The mermaid gown] ->MermaidGown

=== LeatherJacket ===
#speaker Blair
The leather jacket!

~ seduisant_catalogue = true

#speaker Narrator
Sébastion chuckled.

#speaker Sébastion
You have good taste.

#speaker Sébastion
I'll have the collection arranged for you then.

#speaker Blair
Perfect! Thank you so much.

#speaker Sébastion
Of course.

#speaker Sébastion
Have a good day then.

#speaker Narrator
The call ends in a victory

->END

=== MermaidGown ===
#speaker Blair
The mermaid gown would be perfect!

#speaker Sébastion
Mermaid gown?

#speaker Sébastion
You have the wrong house then, my dear.

#speaker Blair
Oh! But I—

#speaker Sébastion
Not to worry. I'm sure the grumpy old Dorian is easy to call up.

#speaker Sébastion
Have a good night then.

#speaker Narrator
The call ends abruptly.

->END