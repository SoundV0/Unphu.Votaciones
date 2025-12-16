import * as React from "react";
import { useState, useEffect } from "react";

import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "./ui/card";
import { Button } from "./ui/button";
import { Input } from "./ui/input";
import { Label } from "./ui/label";
import {
    GraduationCap,
    User,
    Lock,
    Mail,
    Phone,
    ArrowLeft,
    Shield
} from "lucide-react";
import { toast } from "sonner";
import { Alert, AlertDescription } from "./ui/alert";

interface RegisterViewProps {
    onBack: () => void;
}

interface CareerOption {
    careerId: number;
    nombre: string;
    facultad: string;
}

export function RegisterView({ onBack }: RegisterViewProps) {
    const [formData, setFormData] = useState({
        matricula: "",
        nombres: "",
        apellidos: "",
        email: "",
        telefono: "",
        password: "",
        confirmPassword: "",
        careerId: "" // 👈 nueva propiedad
    });

    const [isLoading, setIsLoading] = useState(false);
    const [careers, setCareers] = useState<CareerOption[]>([]);
    const [loadingCareers, setLoadingCareers] = useState(false);

    // ========= CARGAR CARRERAS DESDE EL BACKEND =========
    useEffect(() => {
        const loadCareers = async () => {
            try {
                setLoadingCareers(true);

                const response = await fetch("https://localhost:7005/api/carreras"); // ⚠️ usa tu puerto
                if (!response.ok) {
                    throw new Error("No se pudieron cargar las carreras");
                }

                const data = await response.json();
                // esperamos algo como: [{ careerId: 1, nombre: "...", facultad: "..." }, ...]
                setCareers(data);
            } catch (err) {
                console.error(err);
                toast.error("Error cargando las carreras. Intenta recargar la página.");
            } finally {
                setLoadingCareers(false);
            }
        };

        loadCareers();
    }, []);

    // ========= HELPERS =========

    const handleMatriculaChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        let value = e.target.value.replace(/[^\d-]/g, "");

        if (value.length === 2 && !value.includes("-")) {
            value = value + "-";
        }

        if (value.length <= 7) {
            setFormData({ ...formData, matricula: value });
        }
    };

    const validateMatricula = (value: string): boolean => {
        const regex = /^\d{2}-\d{4}$/;
        return regex.test(value);
    };

    const validateEmail = (email: string): boolean => {
        const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return regex.test(email);
    };

    const handleChange = (field: string, value: string) => {
        setFormData({ ...formData, [field]: value });
    };

    // ========= SUBMIT =========

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();

        if (!validateMatricula(formData.matricula)) {
            toast.error("Formato de matrícula inválido. Debe ser xx-xxxx");
            return;
        }

        if (!validateEmail(formData.email)) {
            toast.error("El correo electrónico no es válido");
            return;
        }

        if (!formData.nombres || !formData.apellidos) {
            toast.error("Completa tus nombres y apellidos");
            return;
        }

        if (!formData.telefono) {
            toast.error("Ingresa tu teléfono");
            return;
        }

        if (!formData.careerId) {
            toast.error("Selecciona tu carrera");
            return;
        }

        if (formData.password.length < 6) {
            toast.error("La contraseña debe tener al menos 6 caracteres");
            return;
        }

        if (formData.password !== formData.confirmPassword) {
            toast.error("Las contraseñas no coinciden");
            return;
        }

        setIsLoading(true);

        try {
            const response = await fetch("https://localhost:7005/api/auth/register", {
                // ⚠️ cambia el puerto si tu backend usa otro
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                credentials: "include",
                body: JSON.stringify({
                    matricula: formData.matricula,
                    nombre: formData.nombres,
                    apellido: formData.apellidos,
                    correoInstitucional: formData.email,
                    telefono: formData.telefono,
                    careerId: Number(formData.careerId),
                    password: formData.password,
                    confirmPassword: formData.confirmPassword
                })
            });

            const data = await response.json().catch(() => ({} as any));

            if (!response.ok || !data?.success) {
                const msg: string =
                    (data && (data.message as string)) ||
                    "No se pudo registrar la cuenta. Verifica tus datos.";
                toast.error(msg);
            } else {
                toast.success(
                    (data.message as string) ??
                    "¡Cuenta creada exitosamente! Ya puedes iniciar sesión."
                );
                onBack();
            }
        } catch {
            toast.error("Error de conexión con el servidor. Intenta de nuevo.");
        } finally {
            setIsLoading(false);
        }
    };

    // ========= UI (misma idea de Figma, con campo nuevo de carrera) =========

    return (
        <div className="min-h-screen bg-gradient-to-br from-green-50 via-white to-emerald-50">
            {/* Header */}
            <div className="bg-unphu-green py-4">
                <div className="container mx-auto px-4">
                    <div className="flex items-center justify-center gap-3">
                        <div className="w-12 h-12 bg-white/20 backdrop-blur-sm rounded-full flex items-center justify-center">
                            <GraduationCap className="w-8 h-8 text-white" />
                        </div>
                        <div className="text-white">
                            <h1 className="text-xl md:text-2xl">UNPHU</h1>
                            <p className="text-sm text-green-100">Registro de Estudiantes</p>
                        </div>
                    </div>
                </div>
            </div>

            <div className="container mx-auto px-4 py-8 md:py-12">
                <div className="max-w-2xl mx-auto">
                    {/* Botón de volver */}
                    <Button
                        variant="outline"
                        onClick={onBack}
                        className="mb-6 border-unphu-green text-unphu-green hover:bg-unphu-green/10"
                    >
                        <ArrowLeft className="w-4 h-4 mr-2" />
                        Volver al inicio de sesión
                    </Button>

                    <Card className="border-2 border-unphu-green/30 shadow-2xl">
                        <CardHeader className="bg-gradient-to-r from-unphu-green to-unphu-green-dark text-white">
                            <CardTitle className="text-white flex items-center gap-2">
                                <User className="w-5 h-5" />
                                Crear Nueva Cuenta
                            </CardTitle>
                            <CardDescription className="text-green-100">
                                Completa el formulario para registrarte en el sistema de votación
                            </CardDescription>
                        </CardHeader>
                        <CardContent className="pt-6">
                            {/* Alerta informativa */}
                            <Alert className="mb-6 border-unphu-green/30 bg-green-50">
                                <Shield className="h-4 w-4 text-unphu-green" />
                                <AlertDescription className="text-unphu-green-dark">
                                    Solo estudiantes activos de UNPHU pueden registrarse. Tu matrícula será
                                    verificada.
                                </AlertDescription>
                            </Alert>

                            <form onSubmit={handleSubmit} className="space-y-5">
                                {/* Matrícula */}
                                <div className="space-y-2">
                                    <Label htmlFor="reg-matricula" className="flex items-center gap-2">
                                        <User className="w-4 h-4 text-unphu-green" />
                                        Matrícula *
                                    </Label>
                                    <Input
                                        id="reg-matricula"
                                        placeholder="xx-xxxx (Ej: 20-1234)"
                                        value={formData.matricula}
                                        onChange={handleMatriculaChange}
                                        required
                                        className="border-2 focus:border-unphu-green h-11"
                                        disabled={isLoading}
                                    />
                                    <p className="text-xs text-muted-foreground">
                                        Tu carrera se detectará automáticamente según tu matrícula
                                    </p>
                                </div>

                                {/* Carrera */}
                                <div className="space-y-2">
                                    <Label htmlFor="career" className="flex items-center gap-2">
                                        <GraduationCap className="w-4 h-4 text-unphu-green" />
                                        Carrera *
                                    </Label>
                                    <select
                                        id="career"
                                        value={formData.careerId}
                                        onChange={(e) => handleChange("careerId", e.target.value)}
                                        disabled={isLoading || loadingCareers}
                                        className="
    border-2
    h-11
    w-full
    rounded-md
    px-3
    py-2
    text-sm
    bg-white
    focus:border-unphu-green
    focus-visible:outline-none
    focus-visible:ring-2
    focus-visible:ring-unphu-green
    focus-visible:ring-offset-2
    disabled:cursor-not-allowed
    disabled:opacity-50
  "
                                    >

                                        <option value="">
                                            {loadingCareers
                                                ? "Cargando carreras..."
                                                : "Selecciona tu carrera"}
                                        </option>
                                        {careers.map((c) => (
                                            <option key={c.careerId} value={c.careerId}>
                                                {c.nombre} - {c.facultad}
                                            </option>
                                        ))}
                                    </select>
                                </div>

                                {/* Nombres y Apellidos */}
                                <div className="grid md:grid-cols-2 gap-4">
                                    <div className="space-y-2">
                                        <Label htmlFor="nombres">Nombres *</Label>
                                        <Input
                                            id="nombres"
                                            placeholder="Ej: Juan Carlos"
                                            value={formData.nombres}
                                            onChange={(e) => handleChange("nombres", e.target.value)}
                                            required
                                            className="border-2 focus:border-unphu-green h-11"
                                            disabled={isLoading}
                                        />
                                    </div>
                                    <div className="space-y-2">
                                        <Label htmlFor="apellidos">Apellidos *</Label>
                                        <Input
                                            id="apellidos"
                                            placeholder="Ej: Pérez García"
                                            value={formData.apellidos}
                                            onChange={(e) => handleChange("apellidos", e.target.value)}
                                            required
                                            className="border-2 focus:border-unphu-green h-11"
                                            disabled={isLoading}
                                        />
                                    </div>
                                </div>

                                {/* Email */}
                                <div className="space-y-2">
                                    <Label htmlFor="email" className="flex items-center gap-2">
                                        <Mail className="w-4 h-4 text-unphu-green" />
                                        Correo Electrónico *
                                    </Label>
                                    <Input
                                        id="email"
                                        type="email"
                                        placeholder="estudiante@unphu.edu.do"
                                        value={formData.email}
                                        onChange={(e) => handleChange("email", e.target.value)}
                                        required
                                        className="border-2 focus:border-unphu-green h-11"
                                        disabled={isLoading}
                                    />
                                </div>

                                {/* Teléfono */}
                                <div className="space-y-2">
                                    <Label htmlFor="telefono" className="flex items-center gap-2">
                                        <Phone className="w-4 h-4 text-unphu-green" />
                                        Teléfono *
                                    </Label>
                                    <Input
                                        id="telefono"
                                        type="tel"
                                        placeholder="(809) 123-4567"
                                        value={formData.telefono}
                                        onChange={(e) => handleChange("telefono", e.target.value)}
                                        required
                                        className="border-2 focus:border-unphu-green h-11"
                                        disabled={isLoading}
                                    />
                                </div>

                                {/* Contraseñas */}
                                <div className="grid md:grid-cols-2 gap-4">
                                    <div className="space-y-2">
                                        <Label htmlFor="password" className="flex items-center gap-2">
                                            <Lock className="w-4 h-4 text-unphu-green" />
                                            Contraseña *
                                        </Label>
                                        <Input
                                            id="password"
                                            type="password"
                                            placeholder="Mínimo 6 caracteres"
                                            value={formData.password}
                                            onChange={(e) => handleChange("password", e.target.value)}
                                            required
                                            className="border-2 focus:border-unphu-green h-11"
                                            disabled={isLoading}
                                        />
                                    </div>
                                    <div className="space-y-2">
                                        <Label htmlFor="confirmPassword">Confirmar Contraseña *</Label>
                                        <Input
                                            id="confirmPassword"
                                            type="password"
                                            placeholder="Repite tu contraseña"
                                            value={formData.confirmPassword}
                                            onChange={(e) =>
                                                handleChange("confirmPassword", e.target.value)
                                            }
                                            required
                                            className="border-2 focus:border-unphu-green h-11"
                                            disabled={isLoading}
                                        />
                                    </div>
                                </div>

                                {/* Indicador de fuerza de contraseña */}
                                {formData.password && (
                                    <div className="space-y-2">
                                        <p className="text-xs text-muted-foreground">
                                            Seguridad de contraseña:
                                        </p>
                                        <div className="flex gap-2">
                                            <div
                                                className={`h-2 flex-1 rounded ${formData.password.length >= 6
                                                        ? "bg-unphu-green"
                                                        : "bg-gray-200"
                                                    }`}
                                            />
                                            <div
                                                className={`h-2 flex-1 rounded ${formData.password.length >= 8
                                                        ? "bg-unphu-green"
                                                        : "bg-gray-200"
                                                    }`}
                                            />
                                            <div
                                                className={`h-2 flex-1 rounded ${formData.password.length >= 10
                                                        ? "bg-unphu-green"
                                                        : "bg-gray-200"
                                                    }`}
                                            />
                                        </div>
                                    </div>
                                )}

                                {/* Términos */}
                                <div className="bg-muted/30 rounded-lg p-4 text-sm text-muted-foreground">
                                    <p>
                                        Al registrarte, aceptas que tus datos sean utilizados únicamente para
                                        el proceso electoral estudiantil de UNPHU.
                                    </p>
                                </div>

                                {/* Botones */}
                                <div className="flex flex-col sm:flex-row gap-3 pt-2">
                                    <Button
                                        type="button"
                                        variant="outline"
                                        onClick={onBack}
                                        className="flex-1 border-2 h-12"
                                        disabled={isLoading}
                                    >
                                        Cancelar
                                    </Button>
                                    <Button
                                        type="submit"
                                        className="flex-1 bg-unphu-green hover:bg-unphu-green-dark h-12"
                                        disabled={isLoading}
                                    >
                                        {isLoading ? (
                                            <>
                                                <div className="w-5 h-5 border-2 border-white border-t-transparent rounded-full animate-spin mr-2" />
                                                Registrando...
                                            </>
                                        ) : (
                                            <>
                                                <User className="w-5 h-5 mr-2" />
                                                Crear Cuenta
                                            </>
                                        )}
                                    </Button>
                                </div>
                            </form>
                        </CardContent>
                    </Card>
                </div>
            </div>

            {/* Footer */}
            <div className="border-t bg-white py-6 mt-12">
                <div className="container mx-auto px-4">
                    <p className="text-center text-sm text-muted-foreground">
                        © 2025 UNPHU - Universidad Nacional Pedro Henríquez Ureña
                    </p>
                </div>
            </div>
        </div>
    );
}
