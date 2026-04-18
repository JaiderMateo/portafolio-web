using FluentValidation.TestHelper;
using Portfolio.Application.Features;
using Xunit;

namespace Portfolio.UnitTests;

public class ValidationTests
{
    [Fact]
    public void CreateContact_invalid_email_fails()
    {
        var v = new CreateContactCommandValidator();
        var r = v.TestValidate(new CreateContactCommand("A", "bad", "S", "msg", null, "127.0.0.1"));
        r.ShouldHaveValidationErrorFor(x => x.Email);
    }
}
