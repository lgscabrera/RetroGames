const arquivosPorNome = {
  'chrono trigger': 'chrono-trigger',
  'crash bandicoot': 'crash-bandicoot',
  diablo: 'diablo',
  'diablo ii': 'diablo-ii',
  'diablo ii lord of destruction': 'diablo-ii-lord-of-destruction',
  'diablo iii': 'diablo-iii',
  'diablo iii reaper of souls': 'diablo-iii-reaper-of-souls',
  'diablo iv': 'diablo-iv',
  'final fantasy vii': 'final-fantasy-vii',
  'goldeneye 007': 'goldeneye-007',
  'gran turismo 2': 'gran-turismo-2',
  hearthstone: 'hearthstone',
  'heroes of the storm': 'heroes-of-the-storm',
  'mario kart 64': 'mario-kart-64',
  'metal gear solid': 'metal-gear-solid',
  'mortal kombat ii': 'mortal-kombat-ii',
  overwatch: 'overwatch',
  'overwatch 2': 'overwatch-2',
  'phantasy star iv': 'phantasy-star-iv',
  pitfall: 'pitfall',
  'pokemon red': 'pokemon-red',
  'sonic the hedgehog 2': 'sonic-the-hedgehog-2',
  starcraft: 'starcraft',
  'starcraft ii heart of the swarm': 'starcraft-ii-heart-of-the-swarm',
  'starcraft ii legacy of the void': 'starcraft-ii-legacy-of-the-void',
  'starcraft ii wings of liberty': 'starcraft-ii-wings-of-liberty',
  'starcraft brood war': 'starcraft-brood-war',
  'street fighter ii turbo': 'street-fighter-ii-turbo',
  'streets of rage 2': 'streets-of-rage-2',
  'super mario 64': 'super-mario-64',
  'super mario world': 'super-mario-world',
  'super metroid': 'super-metroid',
  tetris: 'tetris',
  'the legend of zelda a link to the past': 'the-legend-of-zelda-a-link-to-the-past',
  'the lost vikings': 'the-lost-vikings',
  'warcraft ii tides of darkness': 'warcraft-ii-tides-of-darkness',
  'warcraft iii reign of chaos': 'warcraft-iii-reign-of-chaos',
  'warcraft iii the frozen throne': 'warcraft-iii-the-frozen-throne',
  'warcraft orcs humans': 'warcraft-orcs-and-humans',
  'world of warcraft midnight': 'world-of-warcraft-midnight',
}

const logos = import.meta.glob('../assets/logos/*.png', {
  eager: true,
  import: 'default',
})

const normalizarNome = (nome) =>
  nome
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, ' ')
    .trim()

export function obterLogoDoJogo(nome) {
  const arquivo = arquivosPorNome[normalizarNome(nome)]
  return arquivo ? logos[`../assets/logos/${arquivo}.png`] : null
}
