using UnityEngine;

public class student_01_solution
{
	/*
	 * C# has 'properties', which are fancy getters and setters. 
	 * eg public string Name{ get; set; }
	 * accessing the property is the same as accessing a variable
	 * eg student.Name = "bob"; string name = student.Name;
	 * 
	 */

	// TODO create a property named 'foo' of type unsigned, with a default value of 0
	public uint Foo { get; set; } = 0;

	/*
	 * so that was just a bit of syntactic sugar, it saves us a tiny bit of typing
	 * but, we can actually define the getters and setters and keep the convenient syntax
	 * 
	 * 
	 * public int Troll 
	 * {	
	 *		set { Thread.Sleep(1000); }
	 *		get { return 7; }
	 * }
	 * 
	 * now, this example is funny, but it misses some extra complexity
	 * inside the getter, we can't refer to the property itself (that would be infinite
	 * recursion). we solve this by defining our own private variable as storage, called a 
	 * 'backing store'
	 * 
	 * public int _backed;
	 * public int Backed
	 * {
	 *		get {return _backed; }
	 *		
	 *		// we have another problem here, as we don't have a named variable for what the setter was 
	 *		// called with. Luckily, there's a 'value' keyword
	 *		
	 *		set { _backed = value; }
	 * }
	 */

	// TODO create a property named 'bar' of type int, with a default value of 0
	// the set should make sure the value being set is always between 0 and 100
	// if the value being set is outside that range, it should be clamped to the nearest valid value
	// the getter should always return the value, except when it's 13, then it should return 42 

	private int _bar = 0;
	public int Bar
	{
		get { return _bar; }
		set { 
			if (value < 0) _bar = 0;
			else if (value > 100) _bar = 100;
			else
				_bar = value; }
	}
}
