using System.Collections;
using JetBrains.Annotations;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class dn_tests
{
	[Test]
	public void test_properties_foo()
	{
		var student = new student_01_solution();
		student.Foo = 0;
		Assert.AreEqual(0, student.Foo);
		student.Foo = 0xFFFFFFFF;
		Assert.AreEqual(0xFFFFFFFF, student.Foo);
	}

	[Test]
	public void test_properties_bar()
	{


		var student = new student_01_solution();
		student.Bar = 5;
		Assert.AreEqual(5, student.Bar);
		student.Bar = -10;
		Assert.AreEqual(0, student.Bar);
		student.Bar = 150;
		Assert.AreEqual(100, student.Bar);

	}

	// A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
	// `yield return null;` to skip a frame.
	[UnityTest]
	public IEnumerator NewTestScriptWithEnumeratorPasses()
	{
		// Use the Assert class to test conditions.
		// Use yield to skip a frame.
		yield return null;
	}
}
