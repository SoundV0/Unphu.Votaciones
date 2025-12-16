import { Card, CardContent, CardHeader, CardTitle } from "./ui/card";
import { Button } from "./ui/button";
import { Plancha } from "../types/voting";
import { Check, Users } from "lucide-react";

interface PlanchaCardProps {
  plancha: Plancha;
  isSelected: boolean;
  onSelect: () => void;
  hasVoted: boolean;
}

// Función para generar avatar con iniciales
const getAvatarColor = (index: number): string => {
  const colors = [
    '#16a34a', // verde
    '#2563eb', // azul
    '#dc2626', // rojo
    '#f59e0b', // naranja
    '#8b5cf6', // púrpura
    '#0891b2', // cyan
    '#db2777', // rosa
    '#65a30d', // lima
  ];
  return colors[index % colors.length];
};

const getInitials = (name: string): string => {
  const words = name.split(' ');
  if (words.length >= 2) {
    return (words[0][0] + words[1][0]).toUpperCase();
  }
  return words[0].substring(0, 2).toUpperCase();
};

export function PlanchaCard({ plancha, isSelected, onSelect, hasVoted }: PlanchaCardProps) {
  return (
    <Card 
      className={`relative transition-all duration-300 cursor-pointer ${
        isSelected 
          ? 'border-4 shadow-xl scale-[1.02]' 
          : 'border-2 hover:shadow-lg hover:scale-[1.01]'
      } ${hasVoted ? 'opacity-60 cursor-not-allowed' : ''}`}
      style={{ 
        borderColor: isSelected ? plancha.color : undefined
      }}
      onClick={!hasVoted ? onSelect : undefined}
    >
      {isSelected && (
        <div 
          className="absolute -top-3 -right-3 w-12 h-12 rounded-full flex items-center justify-center shadow-lg z-10"
          style={{ backgroundColor: plancha.color }}
        >
          <Check className="w-6 h-6 text-white" />
        </div>
      )}

      <CardHeader 
        className="text-white relative overflow-hidden"
        style={{ backgroundColor: plancha.color }}
      >
        <div className="relative z-10">
          <div className="flex items-center gap-3 mb-2">
            <div className="w-16 h-16 bg-white/20 backdrop-blur-sm rounded-full flex items-center justify-center">
              <span className="text-3xl">{plancha.number}</span>
            </div>
            <div className="flex-1">
              <CardTitle className="text-white">{plancha.name}</CardTitle>
              <p className="text-white/90 text-sm mt-1">{plancha.slogan}</p>
            </div>
          </div>
        </div>
        <div className="absolute inset-0 opacity-10">
          <Users className="w-32 h-32 absolute -right-8 -bottom-8" />
        </div>
      </CardHeader>

      <CardContent className="pt-6 space-y-6">
              {/* Integrantes */}
              <div>
                  <div className="flex items-center gap-2 mb-4">
                      <Users className="w-5 h-5" style={{ color: plancha.color }} />
                      <p>Integrantes</p>
                  </div>
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                      {plancha.members.map((member, index) => (
                          <div key={index} className="flex items-center gap-3 p-2 rounded-lg bg-muted/50">
                              <div
                                  className="w-12 h-12 rounded-full flex items-center justify-center"
                                  style={{ backgroundColor: getAvatarColor(index) }}
                              >
                                  <p className="text-white text-sm font-bold">{getInitials(member.name)}</p>
                              </div>
                              <div className="flex-1 min-w-0">
                                  {/* Aquí va nombre + apellido */}
                                  <p className="font-medium truncate">{member.name}</p>

                                  {/* Aquí va el cargo (Presidente, Vicepresidente, etc.) */}
                                  <p className="text-sm text-muted-foreground truncate">
                                      {member.position}
                                  </p>
                              </div>
                          </div>
                      ))}
                  </div>
              </div>

        {/* Propuestas */}
        <div>
          <p className="mb-3">Propuestas principales</p>
          <ul className="space-y-2">
            {plancha.proposals.slice(0, 5).map((proposal, index) => (
              <li key={index} className="text-sm text-muted-foreground flex items-start gap-2">
                <span className="mt-1 flex-shrink-0" style={{ color: plancha.color }}>•</span>
                <span>{proposal}</span>
              </li>
            ))}
            {plancha.proposals.length > 5 && (
              <li className="text-sm text-muted-foreground italic">
                Y {plancha.proposals.length - 5} propuestas más...
              </li>
            )}
          </ul>
        </div>

        {/* Botón de selección */}
        {!hasVoted && (
          <Button 
            onClick={onSelect}
            className="w-full"
            variant={isSelected ? "default" : "outline"}
            style={isSelected ? { backgroundColor: plancha.color } : undefined}
          >
            {isSelected ? (
              <>
                <Check className="w-4 h-4 mr-2" />
                Plancha seleccionada
              </>
            ) : (
              `Votar por Plancha ${plancha.number}`
            )}
          </Button>
        )}
      </CardContent>
    </Card>
  );
}