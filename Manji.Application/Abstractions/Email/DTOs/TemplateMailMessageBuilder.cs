using Manji.Application.Abstractions.Email.Templates;

namespace Manji.Application.Abstractions.Email.DTOs
{
    public sealed class TemplateMailMessageBuilder<T> where T : class
    {
        private readonly MailMessageBuilder _inner;
        private readonly IMailTemplate<T> _template;

        internal TemplateMailMessageBuilder(MailMessageBuilder inner, IMailTemplate<T> template)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _template = template ?? throw new ArgumentNullException(nameof(template));
        }

        public MailMessageBuilder WithVariables(T variables)
        {
            ArgumentNullException.ThrowIfNull(variables);
            return _inner.AddTemplate(_template.ID, variables);
        }
    }
}
