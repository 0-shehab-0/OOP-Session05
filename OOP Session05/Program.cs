#region Quistion 1
//Q1  Object Copying 
//a) What happens when you assign one object variable to another object variable? 
//b) Does assigning one object to another create a new object? Explain.
//c) What is the difference between copying an object and copying its reference? 

//a) لما تعمل Assign لمتغير Object لمتغير تاني، بيتم نسخ الـ Reference، وبالتالي المتغيرين بيشاوروا على نفس الـ Object في الذاكرة
//b) لا مش بيعمل Object جديد، هو بس بينسخ الـ Reference الخاص بالـ Object القديم
//c) Object بيعمل نسخة مستقلة تمامًا، والتغيير في واحدة مش بيأثر على التانية
//نسخ  Reference المتغيرين بيشاوروا على نفس الـ Object، وأي تغيير من خلال واحد بيظهر في التاني
#endregion

#region Quistion 2
//Q2  Shallow Copy vs Deep Copy 
//a) What is a Shallow Copy? 
//b) What is a Deep Copy? 
//c) What happens to reference-type members when a Shallow Copy is created? 
//d) What happens to reference-type members when a Deep Copy is created? 
//e) Give one situation where Deep Copy would be safer than Shallow Copy.

//a) بيعمل Object جديد، لكن ال Reference Members بتفضل بتشاور على نفس الـ Objects القديمة.
//b) بيعمل Object جديد، وكمان بيعمل نسخ مستقلة من ال Objects الموجودة جواه
//c) ال Reference Members بتشاور على نفس المكان في الذاكرة
//d) كل Object بيكون عنده نسخة مستقلة من الـ Reference Members.
//e) لما ننسخ بيانات عميل فيها قائمة طلبات (Orders)، الـ Deep Copy أفضل عشان أي تعديل على الطلبات في النسخة الجديدة ما يأثرش على بيانات العميل الأصلي.


#endregion

#region Quistion 3
//Q3  Static Members 
//a) What is a static field, and how is it different from an instance field? 
//b) What is a static method? Can a static method directly access instance members? 
//c) What is a static constructor, and when is it executed? 
//d) What is a static class? Can you create an object from a static class?

//a) Static Field: متغير مشترك بين كل الـ Objects
//Instance Field: كل Object بيكون عنده نسخة خاصة منه

//b) ال Static Method بتخص الـ Class نفسه، ومينفعش توصل مباشرة للـ Instance Members من غير Object.

//c)  هو Constructor بيستخدم لتهيئة الـ Static Members، وبيتنفذ تلقائيًا مرة واحدة فقط قبل أول استخدام للـ Class.

//d) هو Class يحتوي على Static Members فقط، ومينفعش نعمل منه Object.

#endregion