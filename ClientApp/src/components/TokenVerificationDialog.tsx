import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from "./ui/dialog";
import { Button } from "./ui/button";
import { Input } from "./ui/input";
import { Label } from "./ui/label";
import { Shield, Mail, CheckCircle2 } from "lucide-react";
import { useState, useEffect } from "react";
import { toast } from "sonner";

interface TokenVerificationDialogProps {
  open: boolean;
  onConfirm: () => void;
  onCancel: () => void;
  studentEmail: string;
}

export function TokenVerificationDialog({ 
  open, 
  onConfirm, 
  onCancel,
  studentEmail 
}: TokenVerificationDialogProps) {
  const [token, setToken] = useState('');
  const [isVerifying, setIsVerifying] = useState(false);
  const [tokenSent, setTokenSent] = useState(false);

  useEffect(() => {
    if (open && !tokenSent) {
      // Simular envío de token por correo
      setTimeout(() => {
        setTokenSent(true);
        toast.success('Token de verificación enviado a tu correo');
      }, 500);
    }
    
    // Limpiar el token cuando se cierre el diálogo
    if (!open) {
      setToken('');
      setTokenSent(false);
    }
  }, [open, tokenSent]);

  const handleTokenChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value.replace(/\D/g, ''); // Solo números
    if (value.length <= 6) {
      setToken(value);
    }
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    
    if (token.length !== 6) {
      toast.error('El token debe tener 6 dígitos');
      return;
    }

    setIsVerifying(true);

    // Simular verificación del token
    setTimeout(() => {
      // En producción, aquí verificarías el token con el servidor
      // Por ahora, cualquier número de 6 dígitos es válido
      toast.success('Token verificado correctamente');
      setIsVerifying(false);
      onConfirm();
    }, 1000);
  };

  return (
      <Dialog
          open={open}
          onOpenChange={(isOpen: boolean) => {
              if (!isOpen) onCancel();
          }}
      >
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle className="flex items-center gap-2 text-unphu-green">
            <Shield className="w-5 h-5" />
            Verificación de Identidad
          </DialogTitle>
          <DialogDescription>
            Para confirmar tu voto, ingresa el código de verificación enviado a tu correo
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-6 py-4">
          {/* Información del correo */}
          <div className="flex items-center gap-3 p-4 bg-green-50 rounded-lg">
            <div className="w-10 h-10 bg-unphu-green/10 rounded-full flex items-center justify-center flex-shrink-0">
              <Mail className="w-5 h-5 text-unphu-green" />
            </div>
            <div className="flex-1 min-w-0">
              <p className="text-sm">Token enviado a:</p>
              <p className="text-sm truncate text-unphu-green">{studentEmail}</p>
            </div>
            {tokenSent && (
              <CheckCircle2 className="w-5 h-5 text-unphu-green flex-shrink-0" />
            )}
          </div>

          {/* Formulario de token */}
          <form onSubmit={handleSubmit} className="space-y-4">
            <div className="space-y-2">
              <Label htmlFor="token">Código de Verificación</Label>
              <Input
                id="token"
                placeholder="000000"
                value={token}
                onChange={handleTokenChange}
                className="text-center text-2xl tracking-widest h-14 border-2 focus:border-unphu-green"
                maxLength={6}
                autoFocus
                disabled={isVerifying}
              />
              <p className="text-xs text-muted-foreground text-center">
                Ingresa el código de 6 dígitos
              </p>
            </div>

            {/* Indicador visual de progreso */}
            <div className="flex justify-center gap-2">
              {[...Array(6)].map((_, i) => (
                <div
                  key={i}
                  className={`w-3 h-3 rounded-full transition-all ${
                    i < token.length
                      ? 'bg-unphu-green scale-110'
                      : 'bg-gray-200'
                  }`}
                />
              ))}
            </div>

            {/* Botones de acción */}
            <div className="flex flex-col sm:flex-row gap-3 pt-2">
              <Button
                type="button"
                variant="outline"
                onClick={onCancel}
                className="flex-1"
                disabled={isVerifying}
              >
                Cancelar
              </Button>
              <Button
                type="submit"
                className="flex-1 bg-unphu-green hover:bg-unphu-green-dark"
                disabled={token.length !== 6 || isVerifying}
              >
                {isVerifying ? (
                  <>
                    <div className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin mr-2" />
                    Verificando...
                  </>
                ) : (
                  <>
                    <CheckCircle2 className="w-4 h-4 mr-2" />
                    Confirmar Voto
                  </>
                )}
              </Button>
            </div>
          </form>

          {/* Enlace para reenviar */}
          <div className="text-center">
            <button
              type="button"
              className="text-sm text-unphu-green hover:text-unphu-green-dark hover:underline"
              onClick={() => {
                setTokenSent(false);
                  fetch("https://localhost:7005/api/verification/send-token", {
                      method: "POST",
                      headers: { "Content-Type": "application/json" },
                      body: JSON.stringify({ email: studentEmail }),
                  })
                      .then(() => {
                          setTokenSent(true);
                          toast.success("Token enviado correctamente");
                      })
                      .catch(() => {
                          toast.error("No se pudo enviar el token");
                      });

              }}
              disabled={isVerifying}
            >
              ¿No recibiste el código? Reenviar
            </button>
          </div>
        </div>
      </DialogContent>
    </Dialog>
  );
}
