// This code is part of the Sakura framework project. Licensed under the MIT License.
// See the LICENSE file for full license text.

using NUnit.Framework;
using Sakura.Framework.Input;

namespace Sakura.Framework.Tests.Input;

public class KeyEventTest
{
    [Test]
    public void TestNoModifier()
    {
        var e = new KeyEvent(Key.A, KeyModifiers.None, false);

        Assert.Multiple(() =>
        {
            Assert.That(e.ControlPressed, Is.False);
            Assert.That(e.ShiftPressed, Is.False);
            Assert.That(e.AltPressed, Is.False);
        });
    }

    [TestCase(KeyModifiers.Control, true, false, false)]
    [TestCase(KeyModifiers.Shift, false, true, false)]
    [TestCase(KeyModifiers.Alt, false, false, true)]
    [TestCase(KeyModifiers.Control | KeyModifiers.Shift, true, true, false)]
    [TestCase(KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt, true, true, true)]
    public void TestEachModifierReadsOnItsOwn(KeyModifiers modifiers, bool control, bool shift, bool alt)
    {
        var e = new KeyEvent(Key.A, modifiers, false);

        Assert.Multiple(() =>
        {
            Assert.That(e.ControlPressed, Is.EqualTo(control));
            Assert.That(e.ShiftPressed, Is.EqualTo(shift));
            Assert.That(e.AltPressed, Is.EqualTo(alt));
        });
    }
}
