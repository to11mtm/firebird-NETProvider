/*
 *    The contents of this file are subject to the Initial
 *    Developer's Public License Version 1.0 (the "License");
 *    you may not use this file except in compliance with the
 *    License. You may obtain a copy of the License at
 *    https://github.com/FirebirdSQL/NETProvider/raw/master/license.txt.
 *
 *    Software distributed under the License is distributed on
 *    an "AS IS" basis, WITHOUT WARRANTY OF ANY KIND, either
 *    express or implied. See the License for the specific
 *    language governing rights and limitations under the License.
 *
 *    All Rights Reserved.
 */

using System.Linq;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.TestsBase;
using NUnit.Framework;

namespace FirebirdSql.Data.FirebirdClient.Tests;

[NoServerCategory]
public class ExtensionsTests
{
	static readonly string[] Values =
	[
		"",
		"a",
		"abcdef",
		"abc       ",
		"žluťoučký €",
		"😊",
		"😊abc",
		"ab😊c",
		"abc😊",
		"😊😊😊",
		"a😊b😊c   ",
		new string('x', 100) + "😊" + new string('y', 100),
	];

	[TestCaseSource(nameof(Values))]
	public void CountRunesMatchesFramework(string value)
	{
		Assert.AreEqual(value.EnumerateRunes().Count(), value.CountRunes());
	}

	[TestCaseSource(nameof(Values))]
	public void TruncateStringToRuneCountMatchesFramework(string value)
	{
		for (var count = 0; count <= value.Length + 1; count++)
		{
			var expected = string.Concat(value.EnumerateRunes().Take(count));
			Assert.AreEqual(expected, value.TruncateStringToRuneCount(count).ToString(), $"count={count}");
		}
	}

	[Test]
	public void UnpairedSurrogateCountsAsOneRune()
	{
		Assert.AreEqual(3, "a\uD83Db".CountRunes());
		Assert.AreEqual(3, "a\uDE0Ab".CountRunes());
		Assert.AreEqual(2, "a\uD83D".CountRunes());
		Assert.AreEqual("a\uD83D", "a\uD83Db".TruncateStringToRuneCount(2).ToString());
	}
}
