using CEmestre.Core.Domain;

namespace CEmestre.Core.Presentation;

//formatea razones de rechazo de dominio a texto legible para presentación
public static class ReasonFormatter
{
	public static string Format(RejectionReason reason)
	{
		ArgumentNullException.ThrowIfNull(reason);

		return reason.Kind switch
		{
			RejectionKind.CareerBalance => $"No cumple el balance de la carrera {reason.Career}.",
			RejectionKind.AreaLimit => $"No cumple el límite del área {reason.Area}.",
			RejectionKind.Incompatibility => $"Cursos incompatibles: {reason.CourseA} y {reason.CourseB}.",
			_ => throw new ArgumentOutOfRangeException(nameof(reason), reason.Kind, "Tipo de rechazo no soportado.")
		};
	}
}