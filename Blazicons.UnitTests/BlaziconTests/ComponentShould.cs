using System.Text;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using VerifyTests.Blazor;

namespace Blazicons.UnitTests.BlaziconTests;

[TestClass]
public class ComponentShould : VerifyBase
{
    [TestMethod]
    public void InvokeLatestHandlerGivenClickHandlerChanged()
    {
        using var context = new BunitContext();
        var clicked = string.Empty;

        Dictionary<string, object> CreateAttributes(string name)
        {
            return new() { { "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => clicked = name) } };
        }

        var component = context.Render<Blazicon>(parameters =>
        {
            parameters.Add(p => p.Svg, IconFactory.Alert);
            parameters.Add(p => p.Attributes, CreateAttributes("first"));
        });

        foreach (var name in new[] { "second", "third" })
        {
            component.Render(parameters => parameters.Add(p => p.Attributes, CreateAttributes(name)));
            component.Find("svg").Click();

            Assert.AreEqual(name, clicked);
        }
    }

    [TestMethod]
    public void NotRerenderGivenEquivalentParameters()
    {
        using var context = new BunitContext();
        void HandleClick()
        {
            // Only the identity of the handler matters.
        }

        void SetParameters(ComponentParameterCollectionBuilder<Blazicon> parameters)
        {
            parameters.Add(p => p.Svg, SvgIcon.FromPathData("M1 1"));
            parameters.Add(p => p.Attributes, new Dictionary<string, object>
            {
                { "class", "hello" },
                { "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, HandleClick) },
            });
        }

        var component = context.Render<Blazicon>(SetParameters);
        component.Render(SetParameters);
        component.Render(SetParameters);

        Assert.AreEqual(1, component.RenderCount);
    }

    [TestMethod]
    public Task RenderNothingGivenSvgNotSet()
    {
        var template = new Blazicon();

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderSvgGivenSvgSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert,
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RendersWithMergedStyles()
    {
        using var context = new BunitContext();
        var icon = IconFactory.Alert;
        var attributes = new Dictionary<string, object>
        {
            { "style", "display: block;" },
        };

        var component = context.Render<Blazicon>(parameters =>
        {
            parameters.Add(p => p.Svg, icon.WithSize("150%"));
            parameters.Add(p => p.Attributes, attributes);
        });

        var markup = component.Markup;

        return Verify(markup);
    }

    [TestMethod]
    public Task RenderWithAnimationGivenBeatSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.Animate(BlaziconAnimation.Beat),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithAnimationGivenBeatWithCustomDurationSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.Animate(BlaziconAnimation.Beat.WithDuration(2000)),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithAnimationGivenSpinSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.Animate(BlaziconAnimation.Spin),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithColorGivenColorSetAsHex()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.WithColor("#ff0000"),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithSizeGivenSizeSetAsPercentage()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.WithSize("200%"),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithSizeGivenSizeSetAsPixels()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.WithSize("20px"),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithTransformGivenFlipHorizontalSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.FlipHorizontal(),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithTransformGivenFlipVerticalSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.FlipVertical(),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithTransformGivenGrowCalled()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.Grow(2),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithTransformGivenMultipleTransformsSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.Scale(1.5).Rotate(45).PushRight(2).FlipHorizontal(),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithTransformGivenOffsetSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.Offset(1, 0.5),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithTransformGivenPushRightCalled()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.PushRight(2),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithTransformGivenRotationSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.Rotate(45),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithTransformGivenScaleSet()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.Scale(1.5),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public Task RenderWithTransformGivenShrinkCalled()
    {
        var template = new Blazicon
        {
            Svg = IconFactory.Alert.Shrink(2),
        };

        var output = Render.Component(template: template);
        return Verify(output);
    }

    [TestMethod]
    public void RerenderGivenAttributeRemoved()
    {
        using var context = new BunitContext();
        var component = context.Render<Blazicon>(parameters =>
        {
            parameters.Add(p => p.Svg, IconFactory.Alert);
            parameters.Add(p => p.Attributes, new Dictionary<string, object> { { "class", "hello" } });
        });

        component.Render(parameters => parameters.Add(p => p.Attributes, new Dictionary<string, object>()));

        Assert.IsFalse(component.Find("svg").HasAttribute("class"));
    }

    [TestMethod]
    public Task RerenderGivenAttributeValueChanged()
    {
        using var context = new BunitContext();
        var icon = IconFactory.Alert;
        var attributes = new Dictionary<string, object>
        {
            { "class", "hello" },
        };
        var component = context.Render<Blazicon>(parameters =>
        {
            parameters.Add(p => p.Svg, icon);
            parameters.Add(p => p.Attributes, attributes);
        });

        var markup1 = component.Markup;

        attributes["class"] = "world";
        component.Render(parameters =>
        {
            parameters.Add(p => p.Svg, icon);
        });

        var markup2 = component.Markup;
        Assert.AreNotEqual(markup1, markup2);

        return Verify(markup2);
    }

    [TestMethod]
    public void RerenderGivenSameAnimationInstanceModified()
    {
        using var context = new BunitContext();
        var animation = BlaziconAnimation.Beat;
        var icon = IconFactory.Alert.Animate(animation);
        var component = context.Render<Blazicon>(parameters => parameters.Add(p => p.Svg, icon));

        animation.WithDuration(2000);
        component.Render(parameters => parameters.Add(p => p.Svg, icon));

        StringAssert.Contains(component.Find("svg").GetAttribute("style"), "2000ms");
    }

    [TestMethod]
    public void RerenderGivenSameAttributeValueInstanceModified()
    {
        using var context = new BunitContext();
        var state = new StringBuilder("first");
        var attributes = new Dictionary<string, object> { { "data-state", state } };
        var component = context.Render<Blazicon>(parameters =>
        {
            parameters.Add(p => p.Svg, IconFactory.Alert);
            parameters.Add(p => p.Attributes, attributes);
        });

        state.Append("-second");
        component.Render(parameters => parameters.Add(p => p.Attributes, attributes));

        Assert.AreEqual("first-second", component.Find("svg").GetAttribute("data-state"));
    }

    [TestMethod]
    public void RerenderGivenSameSvgInstanceModified()
    {
        using var context = new BunitContext();
        var icon = IconFactory.Alert;
        var component = context.Render<Blazicon>(parameters => parameters.Add(p => p.Svg, icon));

        icon.WithColor("#ff0000");
        component.Render(parameters => parameters.Add(p => p.Svg, icon));

        StringAssert.Contains(component.Find("svg").GetAttribute("style"), "#ff0000");
    }

    [TestMethod]
    public Task RerenderGivenSvgContentChanged()
    {
        using var context = new BunitContext();
        var icon = IconFactory.Alert;
        var component = context.Render<Blazicon>(parameters =>
        {
            parameters.Add(p => p.Svg, icon);
        });

        var markup1 = component.Markup;

        icon = IconFactory.AlertOutline;
        component.Render(parameters =>
        {
            parameters.Add(p => p.Svg, icon);
        });

        var markup2 = component.Markup;
        Assert.AreNotEqual(markup1, markup2);

        return Verify(markup2);
    }

    [TestMethod]
    public void RerenderGivenSvgRemoved()
    {
        using var context = new BunitContext();
        var component = context.Render<Blazicon>(parameters => parameters.Add(p => p.Svg, IconFactory.Alert));

        component.Render(parameters => parameters.Add(p => p.Svg, null));

        Assert.AreEqual(string.Empty, component.Markup);
    }
}