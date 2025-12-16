import * as React from "react";
import { useState } from "react";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "./ui/card";
import { Button } from "./ui/button";
import { Input } from "./ui/input";
import { Label } from "./ui/label";
import { Career } from "../types/voting";
import { GraduationCap, Lock, User, Shield, TrendingUp, Users, AlertCircle } from "lucide-react";
import { Alert, AlertDescription } from "./ui/alert";
import { toast } from "sonner";

interface LoginViewProps {
    careers: Career[];
    onLogin: (careerId: string, studentId: string, studentName: string, studentEmail: string) => void;
    onRegister: () => void;
}

interface LoginApiResponse {
    success: boolean;
    matricula?: string;
    nombreCompleto?: string;
    careerId?: number;
    careerName?: string;
    facultyId?: number;
    facultyName?: string;
    frontendCareerId?: string;
    correoInstitucional?: string; 
    message?: string;
}


export function LoginView({ careers, onLogin, onRegister }: LoginViewProps) {
    const [matricula, setMatricula] = useState("");
    const [password, setPassword] = useState("");
    const [isLoading, setIsLoading] = useState(false);

    const validateMatricula = (value: string): boolean => {
        // Formato: xx-xxxx
        const regex = /^\d{2}-\d{4}$/;
        return regex.test(value);
    };

    const handleMatriculaChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        let value = e.target.value.replace(/[^\d-]/g, ""); // Solo números y guión

        // Auto-agregar el guión después de 2 dígitos
        if (value.length === 2 && !value.includes("-")) {
            value = value + "-";
        }

        // Limitar a 7 caracteres (xx-xxxx)
        if (value.length <= 7) {
            setMatricula(value);
        }
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();

        if (!validateMatricula(matricula)) {
            toast.error("Formato de matrícula inválido. Debe ser xx-xxxx (Ej: 20-1234)");
            return;
        }

        if (!password) {
            toast.error("Por favor ingresa tu contraseña");
            return;
        }

        setIsLoading(true);

        try {
            const response = await fetch("https://localhost:7005/api/auth/login", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                credentials: "include", // para que la cookie de autenticación viaje
                body: JSON.stringify({
                    matricula: matricula,
                    password: password,
                }),
            });

            const data = (await response.json().catch(() => ({}))) as LoginApiResponse;
            console.log("LOGIN API RESPONSE", data);

            if (!response.ok || !data.success) {
                const msg: string = data.message ?? "No se pudo iniciar sesión. Verifica tus datos.";
                toast.error(msg);
            } else {
                const frontendCareerId = data.frontendCareerId ?? "";
                const mat = data.matricula ?? matricula;
                const nombre = data.nombreCompleto ?? "";

                if (!frontendCareerId) {
                    toast.error("No se pudo determinar la carrera del estudiante.");
                    return;
                }

                const email =
                    data.correoInstitucional && data.correoInstitucional.trim() !== ""
                        ? data.correoInstitucional
                        : `@unphu.edu.do`; // fallback solo si no viene nada


                onLogin(frontendCareerId, mat, nombre, email);

            }
        } catch (err) {
            toast.error("Error de conexión con el servidor. Intenta de nuevo.");
        } finally {
            setIsLoading(false);
        }
    };

    // Etiqueta corta personalizada para las tarjetas de “Carreras Participantes”
    const getCareerShortLabel = (career: Career) => {
        switch (career.id) {
            case "informatica":
                return "Sistemas";
            case "ingenieria-industrial":
                return "Industrial";
            case "ingenieria-civil":
                return "Civil";
            default:
                // Para el resto usa la primera palabra (Arquitectura, Medicina, Farmacia, etc.)
                return career.name.split(" ")[0];
        }
    };

    return (
        <div className="min-h-screen bg-gradient-to-br from-green-50 via-white to-emerald-50">
            {/* Header decorativo */}
            <div className="bg-unphu-green py-4">
                <div className="container mx-auto px-4">
                    <div className="flex items-center justify-center gap-3">
                        <div className="w-12 h-12 bg-white/20 backdrop-blur-sm rounded-full flex items-center justify-center">
                            <GraduationCap className="w-8 h-8 text-white" />
                        </div>
                        <div className="text-white">
                            <h1 className="text-xl md:text-2xl">UNPHU</h1>
                            <p className="text-sm text-green-100">Sistema de Votación Electoral</p>
                        </div>
                    </div>
                </div>
            </div>

            <div className="container mx-auto px-4 py-8 md:py-12">
                <div className="max-w-6xl mx-auto">
                    <div className="grid md:grid-cols-2 gap-8 items-start">
                        {/* Panel izquierdo - Información */}
                        <div className="space-y-6">
                            {/* Título principal */}
                            <div>
                                <h2 className="text-3xl md:text-4xl text-unphu-green mb-3">
                                    Elecciones Consejos Estudiantiles 2025
                                </h2>
                                <p className="text-lg text-muted-foreground">
                                    Participa en la elección de tus representantes estudiantiles
                                </p>
                            </div>

                            {/* Información importante */}
                            <Alert className="border-unphu-green/30 bg-green-50">
                                <AlertCircle className="h-4 w-4 text-unphu-green" />
                                <AlertDescription className="text-unphu-green-dark">
                                    Las votaciones están abiertas hasta el 15 de noviembre a las 11:59 PM
                                </AlertDescription>
                            </Alert>

                            {/* Estadísticas */}
                            <Card className="border-unphu-green/20">
                                <CardHeader>
                                    <CardTitle className="text-unphu-green flex items-center gap-2">
                                        <TrendingUp className="w-5 h-5" />
                                        Participación en Tiempo Real
                                    </CardTitle>
                                </CardHeader>
                                <CardContent>
                                    <div className="grid grid-cols-2 gap-4">
                                        <div className="text-center p-4 bg-green-50 rounded-lg">
                                            <div className="text-3xl text-unphu-green mb-1">8,450</div>
                                            <p className="text-sm text-muted-foreground">Votos registrados</p>
                                        </div>
                                        <div className="text-center p-4 bg-green-50 rounded-lg">
                                            <div className="text-3xl text-unphu-green mb-1">73%</div>
                                            <p className="text-sm text-muted-foreground">Participación</p>
                                        </div>
                                    </div>
                                </CardContent>
                            </Card>

                            {/* Características */}
                            <Card className="border-unphu-green/20">
                                <CardHeader>
                                    <CardTitle className="text-unphu-green">¿Por qué votar?</CardTitle>
                                </CardHeader>
                                <CardContent className="space-y-4">
                                    <div className="flex items-start gap-3">
                                        <div className="w-10 h-10 bg-unphu-green/10 rounded-full flex items-center justify-center flex-shrink-0">
                                            <Shield className="w-5 h-5 text-unphu-green" />
                                        </div>
                                        <div>
                                            <p className="mb-1">Seguro y Confidencial</p>
                                            <p className="text-sm text-muted-foreground">
                                                Tu voto es secreto y está protegido
                                            </p>
                                        </div>
                                    </div>
                                    <div className="flex items-start gap-3">
                                        <div className="w-10 h-10 bg-unphu-green/10 rounded-full flex items-center justify-center flex-shrink-0">
                                            <Users className="w-5 h-5 text-unphu-green" />
                                        </div>
                                        <div>
                                            <p className="mb-1">Elige a tus Representantes</p>
                                            <p className="text-sm text-muted-foreground">
                                                Vota por la plancha que mejor te represente
                                            </p>
                                        </div>
                                    </div>
                                    <div className="flex items-start gap-3">
                                        <div className="w-10 h-10 bg-unphu-green/10 rounded-full flex items-center justify-center flex-shrink-0">
                                            <TrendingUp className="w-5 h-5 text-unphu-green" />
                                        </div>
                                        <div>
                                            <p className="mb-1">Resultados en Tiempo Real</p>
                                            <p className="text-sm text-muted-foreground">
                                                Consulta los resultados inmediatamente
                                            </p>
                                        </div>
                                    </div>
                                </CardContent>
                            </Card>

                            {/* Carreras participantes */}
                            <Card className="border-unphu-green/20 hidden md:block">
                                <CardHeader>
                                    <CardTitle className="text-unphu-green">Carreras Participantes</CardTitle>
                                    <CardDescription>11 carreras con votaciones activas</CardDescription>
                                </CardHeader>
                                <CardContent>
                                    <div className="grid grid-cols-4 gap-3">
                                        {careers.map((career) => (
                                            <div
                                                key={career.id}
                                                className="text-center p-2 bg-green-50 rounded-lg hover:bg-green-100 transition-colors"
                                                title={career.name}
                                            >
                                                <div className="text-2xl mb-1">{career.icon}</div>
                                                <p className="text-xs text-muted-foreground truncate">
                                                    {getCareerShortLabel(career)}
                                                </p>
                                            </div>
                                        ))}
                                    </div>
                                </CardContent>
                            </Card>
                        </div>

                        {/* Panel derecho - Formulario de login */}
                        <div className="space-y-6">
                            <Card className="border-2 border-unphu-green/30 shadow-2xl">
                                <CardHeader className="bg-gradient-to-r from-unphu-green to-unphu-green-dark text-white">
                                    <CardTitle className="text-white flex items-center gap-2">
                                        <Lock className="w-5 h-5" />
                                        Iniciar Sesión
                                    </CardTitle>
                                    <CardDescription className="text-green-100">
                                        Ingresa con tu matrícula y contraseña
                                    </CardDescription>
                                </CardHeader>
                                <CardContent className="pt-6">
                                    <form onSubmit={handleSubmit} className="space-y-5">
                                        {/* Matrícula */}
                                        <div className="space-y-2">
                                            <Label htmlFor="matricula" className="flex items-center gap-2">
                                                <User className="w-4 h-4 text-unphu-green" />
                                                Matrícula
                                            </Label>
                                            <Input
                                                id="matricula"
                                                placeholder="xx-xxxx (Ej: 20-1234)"
                                                value={matricula}
                                                onChange={handleMatriculaChange}
                                                required
                                                className="border-2 focus:border-unphu-green text-lg h-12"
                                                disabled={isLoading}
                                            />
                                            <p className="text-xs text-muted-foreground">
                                                Formato: dos dígitos, guión, cuatro dígitos
                                            </p>
                                        </div>

                                        {/* Contraseña */}
                                        <div className="space-y-2">
                                            <Label htmlFor="password" className="flex items-center gap-2">
                                                <Lock className="w-4 h-4 text-unphu-green" />
                                                Contraseña
                                            </Label>
                                            <Input
                                                id="password"
                                                type="password"
                                                placeholder="Ingresa tu contraseña"
                                                value={password}
                                                onChange={(e) => setPassword(e.target.value)}
                                                required
                                                className="border-2 focus:border-unphu-green text-lg h-12"
                                                disabled={isLoading}
                                            />
                                        </div>

                                        {/* Enlace de recuperación */}
                                        <div className="text-right">
                                            <button
                                                type="button"
                                                className="text-sm text-unphu-green hover:text-unphu-green-dark hover:underline"
                                            >
                                                ¿Olvidaste tu contraseña?
                                            </button>
                                        </div>

                                        {/* Botón de login */}
                                        <Button
                                            type="submit"
                                            className="w-full bg-unphu-green hover:bg-unphu-green-dark text-lg h-12"
                                            disabled={isLoading}
                                        >
                                            {isLoading ? (
                                                <>
                                                    <div className="w-5 h-5 border-2 border-white border-t-transparent rounded-full animate-spin mr-2" />
                                                    Verificando...
                                                </>
                                            ) : (
                                                <>
                                                    <Lock className="w-5 h-5 mr-2" />
                                                    Iniciar Sesión
                                                </>
                                            )}
                                        </Button>

                                        {/* Divisor */}
                                        <div className="relative">
                                            <div className="absolute inset-0 flex items-center">
                                                <span className="w-full border-t" />
                                            </div>
                                            <div className="relative flex justify-center text-xs uppercase">
                                                <span className="bg-card px-2 text-muted-foreground">
                                                    ¿No tienes cuenta?
                                                </span>
                                            </div>
                                        </div>

                                        {/* Botón de registro */}
                                        <Button
                                            type="button"
                                            variant="outline"
                                            className="w-full border-2 border-unphu-green text-unphu-green hover:bg-unphu-green/10 text-lg h-12"
                                            onClick={onRegister}
                                            disabled={isLoading}
                                        >
                                            <User className="w-5 h-5 mr-2" />
                                            Registrar Nueva Cuenta
                                        </Button>
                                    </form>
                                </CardContent>
                            </Card>

                            {/* Ayuda */}
                            <Card className="border-unphu-green/20 bg-green-50">
                                <CardContent className="pt-6">
                                    <div className="flex items-start gap-3">
                                        <AlertCircle className="w-5 h-5 text-unphu-green flex-shrink-0 mt-0.5" />
                                        <div className="space-y-2 text-sm">
                                            <p className="text-unphu-green-dark">
                                                <strong>¿Primera vez votando?</strong>
                                            </p>
                                            <p className="text-muted-foreground">
                                                Si no tienes cuenta, puedes registrarte haciendo clic en "Registrar Nueva Cuenta"
                                            </p>
                                            <p className="text-xs text-muted-foreground mt-3">
                                                El sistema detecta automáticamente tu carrera según tu matrícula
                                            </p>
                                        </div>
                                    </div>
                                </CardContent>
                            </Card>
                        </div>
                    </div>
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
